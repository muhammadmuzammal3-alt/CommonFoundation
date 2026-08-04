import { updateObject } from "../../../../shared";
import { GENERIC_CRUD } from "../../../../system";
import { globalConstants, servicePointsConstants } from "../../Constants";

// getting the component name and default actions name from defined constants via decomposition

const {
  COMPONENT_NAME,
  MACHINE_DETAIL,
  SELECTED_CATALOGUE,
  ALL_SERVICE_POINTS,
  ALL_ACTIVATION_HISTORY,
  IS_CATALOGUE_ASSOCIATED,
  SELECTED_DOWNTIME_CATEGORY,
  FORM_STATE_OF_TC_SERVICE_POINTS,
  ASSOCIATED_CATALOGUE_SERVICE_POINTS,
  SERVICE_POINTS_RELATED_SERVICES_RULES,
  SERVICE_POINTS_RELATED_SERVICE_GROUPS,
  IS_CATALOGUE_SERVICE_POINT_MODAL_VISIBLE_VALUE,
} = servicePointsConstants;

const { CREATE, UPDATE, RETRIEVE_All, DELETE, EXPORT_ALL } = GENERIC_CRUD;

// default state
const initialState = {
  serviceGroups: [],
  servicesRules: [],
  machineDetail: {},
  allServicePoints: [],
  allActivationHistory: [],
  selectedCatalogue: null,
  isCatalogueAssociated: false,
  selectedDowntimeCategory: null,
  associatedCatalogueServicePoints: [],
  isCatalogueServicePointModalVisibleValue: true,

  formState: {
    name: "",
    code: "",
    ipAddress: "",
    computerName: "",
    machine: null,
    location: null,
    isActivated: true,
    holidayProfile: null,
    workingSchedule: null,
    messageCatalogue: null,
    inactivationDate: null,
    inactivationReason: null,
    downtimeMessageCategory: null,
  },

  items: [],
  allItemsForExport: [],
  numberOfPages: 0,
  total: 0,
  currentPage: 0,
};

// manupilating the state based on actions and returning the state
export const totalCareServicePoints = (state = initialState, action) => {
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
    case `${COMPONENT_NAME}_${DELETE}${globalConstants.SUCCESS}`:
      const itemToDeleted = [...action.data.ids];
      const remainingData = [...state.items].filter(
        (x) => !itemToDeleted.includes(x.id)
      );
      return updateObject(state, {
        items: remainingData,
        total: state.total - itemToDeleted.length,
      });
    case `${COMPONENT_NAME}_${UPDATE}${globalConstants.SUCCESS}`:
      const updatedData = [...state.items];
      const index = updatedData.findIndex((x) => x.id === action.data.id);
      updatedData[index] = { ...updatedData[index], ...action.data.data };
      return updateObject(state, { items: updatedData });

    case ALL_ACTIVATION_HISTORY:
      return updateObject(state, { allActivationHistory: action.data });
    case ALL_SERVICE_POINTS:
      return updateObject(state, { allServicePoints: action.data.items });
    case SERVICE_POINTS_RELATED_SERVICES_RULES:
      return updateObject(state, { servicesRules: action.data });
    case SERVICE_POINTS_RELATED_SERVICE_GROUPS:
      return updateObject(state, { serviceGroups: action.data });
    case MACHINE_DETAIL:
      return updateObject(state, { machineDetail: action.data });
    case ASSOCIATED_CATALOGUE_SERVICE_POINTS:
      return updateObject(state, {
        associatedCatalogueServicePoints: action.data,
      });
    case SELECTED_CATALOGUE:
      return updateObject(state, { selectedCatalogue: action.data });
    case IS_CATALOGUE_ASSOCIATED:
      return updateObject(state, { isCatalogueAssociated: action.data });
    case SELECTED_DOWNTIME_CATEGORY:
      return updateObject(state, { selectedDowntimeCategory: action.data });
    case IS_CATALOGUE_SERVICE_POINT_MODAL_VISIBLE_VALUE:
      return updateObject(state, {
        isCatalogueServicePointModalVisibleValue: action.data,
      });
    case FORM_STATE_OF_TC_SERVICE_POINTS:
      return updateObject(state, { formState: action.data });
    default:
      return state;
  }
};
