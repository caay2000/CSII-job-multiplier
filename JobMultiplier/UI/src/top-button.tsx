import { Button, Tooltip } from "cs2/ui";
import { StatisticsWindow } from "./window";
import { useWindowOpen, windowActions } from "./window-bindings";

const ICON = "Media/Game/Icons/ZoneIndustrial.svg";

export const GameTopLeftButton = () => {
    const open = useWindowOpen();
    return (
        <>
            <Tooltip tooltip="Job Multiplier" direction="down" delayTime={0}>
                <Button variant="floating" src={ICON} selected={open} onSelect={() => windowActions.setOpen(!open)} />
            </Tooltip>
            {open && <StatisticsWindow />}
        </>
    );
};
