import { updateObject } from "../../../../shared/utility";
import { GENERIC_CRUD } from "../../../../system/global-enums";
import { globalConstants, uploadReportConstants } from "../../Constants";

// getting the component name and default actions name from defined constants via decomposition
const { COMPONENT_NAME, ALL_DATA_SOURCE,ALL_REPORTS_TYPE, MODAL_DATA } = uploadReportConstants;
const { RETRIEVE_All, EXPORT_ALL } = GENERIC_CRUD;

// default state
const initialState = {
    allDataSource: [],
    allReportsType:[],
    modalData:null,
    items: [],
    numberOfPages: 0,
    total: 0,
    currentPage: 0,
    allItemsForExport: [],
};

// manupilating the state based on actions and returning the state
export const uploadReport = (state = initialState, action) => {
    switch (action.type) {
        case `${COMPONENT_NAME}_${RETRIEVE_All}${globalConstants.SUCCESS}`:
            return updateObject(state, action.data);
        case `${COMPONENT_NAME}_${RETRIEVE_All}${globalConstants.FAILURE}`:
            return updateObject(state, { items: [] });
        case `${COMPONENT_NAME}_${EXPORT_ALL}${globalConstants.SUCCESS}`:
            return updateObject(state, { allItemsForExport: action.data.items });
        case `${COMPONENT_NAME}_${EXPORT_ALL}${globalConstants.FAILURE}`:
            return updateObject(state, { allItemsForExport: [] });
        case ALL_DATA_SOURCE:
            return updateObject(state, { allDataSource: action.data.items });
        case ALL_REPORTS_TYPE:
            return updateObject(state, { allReportsType: action.data.items });
        case MODAL_DATA:
            return updateObject(state, { modalData: action.data });
        default:
            return state;
    }
};