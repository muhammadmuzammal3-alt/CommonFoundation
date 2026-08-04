import { updateObject } from "../../../../shared";
import { GENERIC_CRUD } from "../../../../system";
import {
  globalConstants,
  machineConfigurationConstants,
} from "../../Constants";

// getting the component name and default actions name from defined constants via decomposition
const {
  COMPONENT_NAME,
  MACHINE_CONFIGURATION_PERIPHERALS,
  MACHINE_CONFIGURATION_META_DATA,
  MACHINE_CONFIGURATION_IMAGES,
  MACHINE_CONFIGURATION_DETAIL,
  MACHINE_CONFIGURATION_IMAGES_ALL,
} = machineConfigurationConstants;
const { CREATE, UPDATE, RETRIEVE_All, DELETE, EXPORT_ALL } = GENERIC_CRUD;

// default state
const initialState = {
  allMachineConfigurations: [],
  machineConfigurationPeripherals: [],
  machineConfigurationImages: [],
  allMachineConfigurationImages: [],
  machineConfigurationDetail: {},
  items: [],
  allItemsForExport: [],
  numberOfPages: 0,
  total: 0,
  currentPage: 0,
};

// manupilating the state based on actions and returning the state
export const machineConfiguration = (state = initialState, action) => {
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
    case MACHINE_CONFIGURATION_META_DATA:
      return updateObject(state, {
        allMachineConfigurations: action.data.items,
      });
    case MACHINE_CONFIGURATION_PERIPHERALS:
      return updateObject(state, {
        machineConfigurationPeripherals: action.data,
      });
    case MACHINE_CONFIGURATION_IMAGES:
      return updateObject(state, { machineConfigurationImages: action.data });
    case MACHINE_CONFIGURATION_DETAIL:
      return updateObject(state, { machineConfigurationDetail: action.data });
    case MACHINE_CONFIGURATION_IMAGES_ALL:
      return updateObject(state, {
        allMachineConfigurationImages: action.data,
      });
    default:
      return state;
  }
};
