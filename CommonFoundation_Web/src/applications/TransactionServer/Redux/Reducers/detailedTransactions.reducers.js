import { updateObject } from "../../../../shared/utility";
import { GENERIC_CRUD } from "../../../../system/global-enums";
import { globalConstants, detailedTransactionsConstants } from "../../Constants";

// getting the component name and default actions name from defined constants via decomposition
const { COMPONENT_NAME, ALL_BRANCHES, ALL_PRODUCTS } = detailedTransactionsConstants;
const { RETRIEVE_All, EXPORT_ALL } = GENERIC_CRUD;

// default state
const initialState = {
    allBranches: [],
    allProducts: [],

    items: [],
    numberOfPages: 0,
    total: 0,
    currentPage: 0,
    allItemsForExport: [],
};

// manupilating the state based on actions and returning the state
export const detailedTransactions = (state = initialState, action) => {
    switch (action.type) {
        case `${COMPONENT_NAME}_${RETRIEVE_All}${globalConstants.SUCCESS}`:
            return updateObject(state, action.data);
        case `${COMPONENT_NAME}_${RETRIEVE_All}${globalConstants.FAILURE}`:
            return updateObject(state, { items: [] });
        case `${COMPONENT_NAME}_${EXPORT_ALL}${globalConstants.SUCCESS}`:
            return updateObject(state, { allItemsForExport: action.data.items });
        case `${COMPONENT_NAME}_${EXPORT_ALL}${globalConstants.FAILURE}`:
            return updateObject(state, { allItemsForExport: [] });
        case ALL_BRANCHES:
            return updateObject(state, { allBranches: action.data.items });
        case ALL_PRODUCTS:
            return updateObject(state, { allProducts: action.data.items });
        default:
            return state;
    }
};