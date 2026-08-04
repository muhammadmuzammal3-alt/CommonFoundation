import { updateObject } from "../../../../shared";
import { GENERIC_CRUD } from "../../../../system";
import { globalConstants, servicesAndRulesConstants } from "../../Constants";

// getting the component name and default actions name from defined constants via decomposition
const {
    COMPONENT_NAME,
    FORM_STATE,
    ALL_SERVICES_RULES,
    ALL_SERVICE_PIONTS_GROUPS,
    SERVICE_ALL_WORKING_SCHEDULE,
    SERVICES_AND_RULES_RELATED_RULES,
    SERVICES_AND_RULES_RELATED_SERVICE_POINTS,
    SERVICES_AND_RULES_RELATED_GLOBAL_MESSAGES,
    SERVICES_AND_RULES_RELATED_SERVICE_PIONTS_GROUPS
} = servicesAndRulesConstants;
const { CREATE, RETRIEVE_All, EXPORT_ALL } = GENERIC_CRUD;

// default state
const initialState = {
    allServicesRules: [],
    allServicePointsGroups: [],
    allWorkingSchedules:[],
    formState: {
        serviceName: "",
        description: "",
        isCritical: 0,
        servicePoints: [],
        servicePointsGroups: [],
        globalMessages: [],
        servicesRules: [],
        workingSchedule:null
    },
    items: [],
    allItemsForExport: [],
    numberOfPages: 0,
    total: 0,
    currentPage: 0,
};

// manupilating the state based on actions and returning the state
export const servicesAndRules = (state = initialState, action) => {
    let updatedData;
    switch (action.type) {
        case `${COMPONENT_NAME}_${RETRIEVE_All}${globalConstants.SUCCESS}`:
            return updateObject(state, action.data);
        case `${COMPONENT_NAME}_${RETRIEVE_All}${globalConstants.FAILURE}`:
            return updateObject(state, { items: [] });
        case `${COMPONENT_NAME}_${EXPORT_ALL}${globalConstants.SUCCESS}`:
            return updateObject(state, { allItemsForExport: action.data.items });
        case `${COMPONENT_NAME}_${EXPORT_ALL}${globalConstants.FAILURE}`:
            return updateObject(state, { allItemsForExport: [] });
        case `${COMPONENT_NAME}_${CREATE}${globalConstants.SUCCESS}`:
            const newData = [...state.items];
            newData.push(action.data);
            return updateObject(state, { items: newData, total: state.total + 1 });
        case ALL_SERVICE_PIONTS_GROUPS:
            return updateObject(state, { allServicePointsGroups: action.data.items });
        case SERVICES_AND_RULES_RELATED_SERVICE_POINTS:
            updatedData = state.formState;
            updatedData.servicePoints = action.data;
            return updateObject(state, { formState: updatedData });
        case SERVICES_AND_RULES_RELATED_SERVICE_PIONTS_GROUPS:
            updatedData = state.formState;
            updatedData.servicePointsGroups = action.data;
            return updateObject(state, { formState: updatedData });
        case SERVICES_AND_RULES_RELATED_GLOBAL_MESSAGES:
            updatedData = state.formState;
            updatedData.globalMessages = action.data;
            return updateObject(state, { formState: updatedData });
        case SERVICES_AND_RULES_RELATED_RULES:
            updatedData = state.formState;
            updatedData.servicesRules = action.data;
            return updateObject(state, { formState: updatedData });
        case ALL_SERVICES_RULES:
            return updateObject(state, { allServicesRules: action.data.items });
        case SERVICE_ALL_WORKING_SCHEDULE:
            return updateObject(state, { allWorkingSchedules: action.data.items });
        case FORM_STATE:
            return updateObject(state, { formState: action.data });
        default:
            return state;
    }
};
