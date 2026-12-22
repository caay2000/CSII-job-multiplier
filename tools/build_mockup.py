import base64, json, os, re, sys, zipfile
from pathlib import Path

GAME = Path(os.environ.get("CS2_DATA", "/mnt/c/Program Files (x86)/Steam/steamapps/common/Cities Skylines II/Cities2_Data")) / "Content/Game"
MEDIA = GAME / "UI/Media/Game"
ROOT = Path(__file__).resolve().parent.parent


def read_locale():
    data = zipfile.ZipFile(GAME / "Locale.cok").read("en-US.loc")

    def read_string(pos):
        length = shift = 0
        while True:
            byte = data[pos]
            pos += 1
            length |= (byte & 127) << shift
            shift += 7
            if byte < 128:
                return data[pos:pos + length].decode("utf-8", "replace"), pos + length

    entries = {}
    pattern = rb"(Resources\.TITLE|Services\.NAME|SubServices\.NAME|SelectedInfoPanel\.EDUCATION_LEVELS)\["
    for match in re.finditer(pattern, data):
        key, after = read_string(match.start() - 1)
        if key.startswith(match.group(1).decode()) and key.endswith("]"):
            entries[key] = read_string(after)[0]
    return entries


LOCALE = read_locale()


def data_uri(path, mime):
    return f"data:{mime};base64," + base64.b64encode(path.read_bytes()).decode()


def icon(path):
    return data_uri(MEDIA / path, "image/svg+xml")


def resource(key):
    return {"id": key, "name": LOCALE[f"Resources.TITLE[{key}]"], "icon": icon(f"Resources/{key}.svg")}


def entry(item_id, name, icon_name):
    return {"id": item_id, "name": name, "icon": icon(f"Icons/{icon_name}.svg")}


def school(level):
    return entry(f"School{level}", LOCALE[f"SelectedInfoPanel.EDUCATION_LEVELS[{level}]"], "Education")


PROCESSED = ["ConvenienceFood", "Food", "Beverages", "Textiles", "Timber", "Paper", "Furniture", "Metals", "Steel",
             "Minerals", "Concrete", "Machinery", "Electronics", "Vehicles", "Petrochemicals", "Plastics",
             "Chemicals", "Pharmaceuticals"]
EXTRACTED = ["Grain", "Vegetables", "Cotton", "Livestock", "Fish", "Wood", "Oil", "Ore", "Coal", "Stone"]
SOLD = ["ConvenienceFood", "Food", "Beverages", "Meals", "Textiles", "Paper", "Furniture", "Electronics", "Vehicles",
        "Petrochemicals", "Plastics", "Chemicals", "Pharmaceuticals", "Lodging", "Entertainment", "Recreation"]
OFFICE = ["Software", "Telecom", "Financial", "Media"]


def categories():
    service = lambda key: LOCALE[f"Services.NAME[{key}]"]
    return [
        {"id": "industry", "name": "Industry", "icon": icon("Icons/ZoneIndustrial.svg"), "groups": [
            {"name": "Processing", "items": [resource(r) for r in PROCESSED]},
            {"name": "Raw materials", "items": [resource(r) for r in EXTRACTED]},
            {"name": "Storage", "items": [entry("Warehouses", "Warehouses", "ZoneIndustrialWarehouses")]}]},
        {"id": "commerce", "name": "Commerce", "icon": icon("Icons/ZoneCommercial.svg"), "groups": [
            {"name": "Shops and leisure", "items": [resource(r) for r in SOLD]}]},
        {"id": "office", "name": "Offices", "icon": icon("Icons/ZoneOffice.svg"), "groups": [
            {"name": "Offices", "items": [resource(r) for r in OFFICE]}]},
        {"id": "services", "name": "City services", "icon": icon("Icons/Administration.svg"), "groups": [
            {"name": service("Education & Research"), "items": [
                school("Elementary"), school("HighSchool"), school("College"), school("University"),
                entry("Research", LOCALE["SubServices.NAME[Research]"], "Education")]},
            {"name": service("Health & Deathcare"), "items": [
                entry("Healthcare", LOCALE["SubServices.NAME[Healthcare]"], "Healthcare"),
                entry("Deathcare", LOCALE["SubServices.NAME[Deathcare]"], "Deathcare")]},
            {"name": service("Police & Administration"), "items": [
                entry("Police", LOCALE["SubServices.NAME[Police]"], "Police"),
                entry("Prison", "Prisons", "Police"),
                entry("Administration", LOCALE["SubServices.NAME[Administration]"], "Administration"),
                entry("Welfare", "Welfare offices", "Administration")]},
            {"name": service("Fire & Rescue"), "items": [
                entry("Fire", service("Fire & Rescue"), "FireSafety"),
                entry("Disaster", "Disaster control", "FireSafety")]},
            {"name": "Utilities", "items": [
                entry("Garbage", service("Garbage Management"), "Garbage"),
                entry("Power", service("Electricity"), "Electricity"),
                entry("Water", service("Water & Sewage"), "Water"),
                entry("RoadMaintenance", "Road maintenance", "RoadsServices")]},
            {"name": service("Communications"), "items": [
                entry("Post", "Post", "PostService"),
                entry("Telecoms", "Telecom facilities", "Communications")]},
            {"name": service("Transportation"), "items": [
                entry("Bus", "Bus", "Bus"), entry("Tram", "Tram", "Tram"), entry("Subway", "Subway", "Subway"),
                entry("Train", "Train", "Train"), entry("Ship", "Ship and ferry", "Ship"),
                entry("Air", "Air", "Airplane"), entry("Parking", "Parking", "Parking")]},
            {"name": service("Parks & Recreation"), "items": [
                entry("Parks", service("Parks & Recreation"), "ParksAndRecreation")]}]}]


def main():
    fonts = "".join(
        f"@font-face{{font-family:Overpass;font-weight:{weight};src:url({data_uri(GAME / f'UI/Fonts/Overpass-{name}.ttf', 'font/ttf')})}}"
        for name, weight in (("Regular", 400), ("Bold", 700)))
    template = (ROOT / "tools/mockup_template.html").read_text()
    html = template.replace("/*FONTS*/", fonts).replace("/*DATA*/", json.dumps(categories()))
    target = ROOT / "docs/mockups/multiplier-window.html"
    target.write_text(html)
    print(target, f"{len(html) // 1024} KB")


if __name__ == "__main__":
    sys.exit(main())
