import { updateObject } from "../../../../shared";
import { dashboardConstants } from "../../Constants";

// getting the component name and default actions name from defined constants via decomposition
const { ALL_CONSOLES_DATA, REFRESH_CONSOLE_DATA } = dashboardConstants;

// default state
const initialState = {
    allConsolesData: [],
    refreshConsoleData: {}
};
// manupilating the state based on actions and returning the state
export const dashboard = (state = initialState, action) => {
    switch (action.type) {
        case ALL_CONSOLES_DATA:
            return updateObject(state, {
                allConsolesData: action.data,
            });
        case REFRESH_CONSOLE_DATA:
            return updateObject(state, {
                refreshConsoleData: action.data,
            });
        default:
            return state;
    }
};



