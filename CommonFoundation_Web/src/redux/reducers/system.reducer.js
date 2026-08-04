import { GENERIC_CRUD } from "../../system/global-enums";
import { updateObject } from "../../shared";
import { globalConstants, globalSystemConstants } from "../../constants";
import {
  getItemFromStorage,
  setItemToStorage,
  encryptObject,
  decryptObject,
} from "../../system";

const encryptedColumnPreferences =
  getItemFromStorage(process.env.REACT_APP_USER_COLUMN_PREFERENCES) || "";
const colPreferences = decryptObject(encryptedColumnPreferences);

const columnPreferences = colPreferences;

const { RETRIEVE_All, EXPORT_ALL } = GENERIC_CRUD;

const initialState = {
  clearFilter: null,
  filterExpression: "",
  everythingSelected: false,
  allRowsToggler: () => {},
  isSelectAll: true,
  actionDropdown: false,
  machineConfigurationDropdownFlag: false,
  selectedRows: [],
  rowData: null,
  isModalFormVisibleValue: true,
  isExportModalClose: true,
  SelectedMachineRows: [],
  screenColumnPreferences: [],
  screenColumnHeaders: [],
  spinnerActions: [],
  applications: null,
  columnPreferences: columnPreferences ? columnPreferences : [],
  isWizardStepChangeComplete: false,
  isModalViewFormCloseValue: true,
  isDeleteModalCloseValue: true,
  auditIems: {
    items: [],
    allItemsForExport: [],
    numberOfPages: 0,
    total: 0,
    currentPage: 0,
  },
};
// default reducer i.e. ux manupilation
export const system = (state = initialState, action) => {
  switch (action.type) {
    case globalSystemConstants.VIEW_FORM:
      return updateObject(state, { isModalFormVisibleValue: action.data });
    case globalSystemConstants.EXPORT_MODAL:
      return updateObject(state, { isExportModalClose: action.data });
    case globalSystemConstants.SELECTED_MACHINE_ROWS:
      return updateObject(state, { SelectedMachineRows: action.data });
    case globalSystemConstants.ACTION_DROPDOWN:
      return updateObject(state, { actionDropdown: action.data });
    case globalSystemConstants.SELECTED_ROWS:
      return updateObject(state, { selectedRows: action.data });
    case globalSystemConstants.ALL_COLUMNS_PREFERENCES:
      setItemToStorage(
        process.env.REACT_APP_USER_COLUMN_PREFERENCES,
        encryptObject(action.data)
      );
      return updateObject(state, { columnPreferences: action.data });
    case globalSystemConstants.SCREEN_COLUMN_PREFERENCES:
      return updateObject(state, { screenColumnPreferences: action.data });
    case globalSystemConstants.SCREEN_COLUMN_ORDER:
      return updateObject(state, { screenColumnPreferences: action.data });
    case globalSystemConstants.SCREEN_COLUMN_HEADERS:
      return updateObject(state, { screenColumnHeaders: action.data });
    case globalSystemConstants.READONLY_MODAL_FORM:
      return updateObject(state, { rowData: action.data });
    case globalSystemConstants.SPINNER_ACTIVATE:
      const actionsArr = [...state.spinnerActions];
      actionsArr.push(action.data);
      return updateObject(state, {
        spinnerActions: actionsArr,
      });
    case globalSystemConstants.SPINNER_DIACTIVATE:
      return updateObject(state, {
        spinnerActions: state.spinnerActions.filter((f) => f !== action.data),
      });
    case `${globalSystemConstants.AUDIT_COMPONENT}_${RETRIEVE_All}${globalConstants.SUCCESS}`:
      return updateObject(state, {
        auditIems: updateObject(state.auditIems, action.data),
      });
    case `${globalSystemConstants.AUDIT_COMPONENT}_${EXPORT_ALL}${globalConstants.SUCCESS}`:
      return updateObject(state, {
        auditIems: updateObject(state.auditIems, {
          allItemsForExport: action.data.items,
        }),
      });

    case `${globalSystemConstants.AUDIT_COMPONENT}_${EXPORT_ALL}${globalConstants.FAILURE}`:
      return updateObject(state, {
        auditIems: updateObject(state.auditIems, { allItemsForExport: [] }),
      });
    case globalSystemConstants.IS_SELECT_ALL:
      return updateObject(state, { isSelectAll: action.data });
    case globalSystemConstants.ALL_ROWS_TOGGLER:
      return updateObject(state, { allRowsToggler: action.data });
    case globalSystemConstants.EVERYTHING_SELECTED:
      return updateObject(state, { everythingSelected: action.data });
    case globalSystemConstants.CLEAR_SELECTED_ROWS:
      return updateObject(state, { selectedRows: [] });
    case globalSystemConstants.FILTER_EXPRESSION:
      return updateObject(state, { filterExpression: action.data });
    case globalSystemConstants.CLEAR_FILER:
      return updateObject(state, { clearFilter: action.data });
    case "APPLICATIONS":
      return updateObject(state, { applications: action.data });
    case "APPLICATIONS_LIST":
      return updateObject(state, { applications: action.data });
    case globalSystemConstants.MACHINE_CONFIGURATION_DROPDOWN:
      return updateObject(state, {
        machineConfigurationDropdownFlag: action.data,
      });
    case globalSystemConstants.WIZARD_STEP_CHANGE:
      return updateObject(state, { isWizardStepChangeComplete: action.data });
    case globalSystemConstants.MODAL_VIEW_FORM:
      return updateObject(state, { isModalViewFormCloseValue: action.data });
    case globalSystemConstants.DELETE_MODAL:
      return updateObject(state, { isDeleteModalCloseValue: action.data });
    default:
      return state;
  }
};
