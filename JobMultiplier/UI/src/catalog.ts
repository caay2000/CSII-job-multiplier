export interface CatalogueEntry {
    key: string;
    name: string;
    icon: string;
}

export interface CatalogueGroup {
    name: string;
    items: CatalogueEntry[];
}

export interface CatalogueCategory {
    id: string;
    name: string;
    icon: string;
    groups: CatalogueGroup[];
}

export const CATALOGUE: CatalogueCategory[] = [
    {
        id: "industry",
        name: "Industry",
        icon: "Media/Game/Icons/ZoneIndustrial.svg",
        groups: [
            { name: "Processing", items: [
                { key: "industry.ConvenienceFood", name: "Convenience Food", icon: "Media/Game/Resources/ConvenienceFood.svg" },
                { key: "industry.Food", name: "Food", icon: "Media/Game/Resources/Food.svg" },
                { key: "industry.Beverages", name: "Beverages", icon: "Media/Game/Resources/Beverages.svg" },
                { key: "industry.Textiles", name: "Textiles", icon: "Media/Game/Resources/Textiles.svg" },
                { key: "industry.Timber", name: "Timber", icon: "Media/Game/Resources/Timber.svg" },
                { key: "industry.Paper", name: "Paper", icon: "Media/Game/Resources/Paper.svg" },
                { key: "industry.Furniture", name: "Furniture", icon: "Media/Game/Resources/Furniture.svg" },
                { key: "industry.Metals", name: "Metals", icon: "Media/Game/Resources/Metals.svg" },
                { key: "industry.Steel", name: "Steel", icon: "Media/Game/Resources/Steel.svg" },
                { key: "industry.Minerals", name: "Minerals", icon: "Media/Game/Resources/Minerals.svg" },
                { key: "industry.Concrete", name: "Concrete", icon: "Media/Game/Resources/Concrete.svg" },
                { key: "industry.Machinery", name: "Machinery", icon: "Media/Game/Resources/Machinery.svg" },
                { key: "industry.Electronics", name: "Electronics", icon: "Media/Game/Resources/Electronics.svg" },
                { key: "industry.Vehicles", name: "Vehicles", icon: "Media/Game/Resources/Vehicles.svg" },
                { key: "industry.Petrochemicals", name: "Petrochemicals", icon: "Media/Game/Resources/Petrochemicals.svg" },
                { key: "industry.Plastics", name: "Plastics", icon: "Media/Game/Resources/Plastics.svg" },
                { key: "industry.Chemicals", name: "Chemicals", icon: "Media/Game/Resources/Chemicals.svg" },
                { key: "industry.Pharmaceuticals", name: "Pharmaceuticals", icon: "Media/Game/Resources/Pharmaceuticals.svg" }
            ] },
            { name: "Raw materials", items: [
                { key: "industry.Grain", name: "Grain", icon: "Media/Game/Resources/Grain.svg" },
                { key: "industry.Vegetables", name: "Vegetables", icon: "Media/Game/Resources/Vegetables.svg" },
                { key: "industry.Cotton", name: "Cotton", icon: "Media/Game/Resources/Cotton.svg" },
                { key: "industry.Livestock", name: "Livestock", icon: "Media/Game/Resources/Livestock.svg" },
                { key: "industry.Fish", name: "Fish", icon: "Media/Game/Resources/Fish.svg" },
                { key: "industry.Wood", name: "Wood", icon: "Media/Game/Resources/Wood.svg" },
                { key: "industry.Oil", name: "Crude Oil", icon: "Media/Game/Resources/Oil.svg" },
                { key: "industry.Ore", name: "Metal Ore", icon: "Media/Game/Resources/Ore.svg" },
                { key: "industry.Coal", name: "Coal", icon: "Media/Game/Resources/Coal.svg" },
                { key: "industry.Stone", name: "Stone", icon: "Media/Game/Resources/Stone.svg" }
            ] },
            { name: "Storage", items: [
                { key: "industry.Warehouses", name: "Warehouses", icon: "Media/Game/Icons/ZoneIndustrialWarehouses.svg" }
            ] }
        ],
    },
    {
        id: "commerce",
        name: "Commerce",
        icon: "Media/Game/Icons/ZoneCommercial.svg",
        groups: [
            { name: "Shops and leisure", items: [
                { key: "commerce.ConvenienceFood", name: "Convenience Food", icon: "Media/Game/Resources/ConvenienceFood.svg" },
                { key: "commerce.Food", name: "Food", icon: "Media/Game/Resources/Food.svg" },
                { key: "commerce.Beverages", name: "Beverages", icon: "Media/Game/Resources/Beverages.svg" },
                { key: "commerce.Meals", name: "Meals", icon: "Media/Game/Resources/Meals.svg" },
                { key: "commerce.Textiles", name: "Textiles", icon: "Media/Game/Resources/Textiles.svg" },
                { key: "commerce.Paper", name: "Paper", icon: "Media/Game/Resources/Paper.svg" },
                { key: "commerce.Furniture", name: "Furniture", icon: "Media/Game/Resources/Furniture.svg" },
                { key: "commerce.Electronics", name: "Electronics", icon: "Media/Game/Resources/Electronics.svg" },
                { key: "commerce.Vehicles", name: "Vehicles", icon: "Media/Game/Resources/Vehicles.svg" },
                { key: "commerce.Petrochemicals", name: "Petrochemicals", icon: "Media/Game/Resources/Petrochemicals.svg" },
                { key: "commerce.Plastics", name: "Plastics", icon: "Media/Game/Resources/Plastics.svg" },
                { key: "commerce.Chemicals", name: "Chemicals", icon: "Media/Game/Resources/Chemicals.svg" },
                { key: "commerce.Pharmaceuticals", name: "Pharmaceuticals", icon: "Media/Game/Resources/Pharmaceuticals.svg" },
                { key: "commerce.Lodging", name: "Lodging", icon: "Media/Game/Resources/Lodging.svg" },
                { key: "commerce.Entertainment", name: "Entertainment", icon: "Media/Game/Resources/Entertainment.svg" },
                { key: "commerce.Recreation", name: "Recreation", icon: "Media/Game/Resources/Recreation.svg" }
            ] }
        ],
    },
    {
        id: "office",
        name: "Offices",
        icon: "Media/Game/Icons/ZoneOffice.svg",
        groups: [
            { name: "Offices", items: [
                { key: "office.Software", name: "Software", icon: "Media/Game/Resources/Software.svg" },
                { key: "office.Telecom", name: "Telecom", icon: "Media/Game/Resources/Telecom.svg" },
                { key: "office.Financial", name: "Financial", icon: "Media/Game/Resources/Financial.svg" },
                { key: "office.Media", name: "Media", icon: "Media/Game/Resources/Media.svg" }
            ] }
        ],
    },
    {
        id: "services",
        name: "City services",
        icon: "Media/Game/Icons/Administration.svg",
        groups: [
            { name: "Education & Research", items: [
                { key: "services.Elementary", name: "Elementary School", icon: "Media/Game/Icons/Education.svg" },
                { key: "services.HighSchool", name: "High School", icon: "Media/Game/Icons/Education.svg" },
                { key: "services.College", name: "College", icon: "Media/Game/Icons/Education.svg" },
                { key: "services.University", name: "University", icon: "Media/Game/Icons/Education.svg" },
                { key: "services.Research", name: "Research", icon: "Media/Game/Icons/Education.svg" }
            ] },
            { name: "Healthcare & Deathcare", items: [
                { key: "services.Healthcare", name: "Healthcare", icon: "Media/Game/Icons/Healthcare.svg" },
                { key: "services.Deathcare", name: "Deathcare", icon: "Media/Game/Icons/Deathcare.svg" }
            ] },
            { name: "Police & Administration", items: [
                { key: "services.Police", name: "Police", icon: "Media/Game/Icons/Police.svg" },
                { key: "services.Prison", name: "Prisons", icon: "Media/Game/Icons/Police.svg" },
                { key: "services.Administration", name: "Administration", icon: "Media/Game/Icons/Administration.svg" },
                { key: "services.Welfare", name: "Welfare offices", icon: "Media/Game/Icons/Administration.svg" }
            ] },
            { name: "Fire & Rescue", items: [
                { key: "services.Fire", name: "Fire & Rescue", icon: "Media/Game/Icons/FireSafety.svg" },
                { key: "services.Disaster", name: "Disaster control", icon: "Media/Game/Icons/FireSafety.svg" }
            ] },
            { name: "Utilities", items: [
                { key: "services.Garbage", name: "Garbage Management", icon: "Media/Game/Icons/Garbage.svg" },
                { key: "services.Power", name: "Electricity", icon: "Media/Game/Icons/Electricity.svg" },
                { key: "services.Water", name: "Water & Sewage", icon: "Media/Game/Icons/Water.svg" },
                { key: "services.RoadMaintenance", name: "Road maintenance", icon: "Media/Game/Icons/RoadsServices.svg" }
            ] },
            { name: "Communications", items: [
                { key: "services.Post", name: "Post", icon: "Media/Game/Icons/PostService.svg" },
                { key: "services.Telecoms", name: "Telecom facilities", icon: "Media/Game/Icons/Communications.svg" }
            ] },
            { name: "Transportation", items: [
                { key: "services.Bus", name: "Bus", icon: "Media/Game/Icons/Bus.svg" },
                { key: "services.Tram", name: "Tram", icon: "Media/Game/Icons/Tram.svg" },
                { key: "services.Subway", name: "Subway", icon: "Media/Game/Icons/Subway.svg" },
                { key: "services.Train", name: "Train", icon: "Media/Game/Icons/Train.svg" },
                { key: "services.Ship", name: "Ship and ferry", icon: "Media/Game/Icons/Ship.svg" },
                { key: "services.Air", name: "Air", icon: "Media/Game/Icons/Airplane.svg" },
                { key: "services.Parking", name: "Parking", icon: "Media/Game/Icons/Parking.svg" }
            ] },
            { name: "Parks & Recreation", items: [
                { key: "services.Parks", name: "Parks & Recreation", icon: "Media/Game/Icons/ParksAndRecreation.svg" }
            ] },
            { name: "Other", items: [
                { key: "services.Other", name: "Other services", icon: "Media/Game/Icons/Administration.svg" }
            ] }
        ],
    },
];
