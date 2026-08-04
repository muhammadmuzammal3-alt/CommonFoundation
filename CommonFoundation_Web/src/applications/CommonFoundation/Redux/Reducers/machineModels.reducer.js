import { updateObject } from "../../../../shared";
import { GENERIC_CRUD } from "../../../../system";
import { globalConstants, machineModelsConstants } from "../../Constants";

// getting the component name and default actions name from defined constants via decomposition
const {
  COMPONENT_NAME,
  MACHINE_MODELS_META_DATA,
  MACHINE_MODEL_PERIPHERALS,
  MACHINE_MODEL_IMAGES,
  FORM_STATE_OF_MACHINE_MODELS,
} = machineModelsConstants;
const { CREATE, UPDATE, RETRIEVE_All, DELETE, EXPORT_ALL } = GENERIC_CRUD;

// default state
const initialState = {
  allMachineModels: [],
  allImages: [],
  machineModelPeripherals: [],
  items: [],
  allItemsForExport: [],
  numberOfPages: 0,
  total: 0,
  currentPage: 0,

  formState: {
    name: "",
    code: "",
    image: [],
    machineFamily: null,
  },
};

// manupilating the state based on actions and returning the state
export const machineModels = (state = initialState, action) => {
  switch (action.type) {
    case COMPONENT_NAME + "_" + RETRIEVE_All + globalConstants.SUCCESS:
      return updateObject(state, action.data);
    case COMPONENT_NAME + "_" + RETRIEVE_All + globalConstants.FAILURE:
      return updateObject(state, { items: [] });
    case COMPONENT_NAME + "_" + EXPORT_ALL + globalConstants.SUCCESS:
      return updateObject(state, { allItemsForExport: action.data.items });
    case COMPONENT_NAME + "_" + EXPORT_ALL + globalConstants.FAILURE:
      return updateObject(state, { allItemsForExport: [] });
    case COMPONENT_NAME + "_" + CREATE + globalConstants.SUCCESS:
      let newData = [...state.items];
      newData.push(action.data);
      return updateObject(state, { items: newData, total: state.total + 1 });
    case COMPONENT_NAME + "_" + DELETE + globalConstants.SUCCESS:
      let itemToDeleted = [...action.data.ids];
      let remainingData = [...state.items].filter(
        (x) => !itemToDeleted.includes(x.id)
      );
      return updateObject(state, {
        items: remainingData,
        total: state.total - itemToDeleted.length,
      });

    case COMPONENT_NAME + "_" + UPDATE + globalConstants.SUCCESS:
      let updatedData = [...state.items];
      let index = updatedData.findIndex((x) => x.id === action.data.id);

      updatedData[index] = { ...updatedData[index], ...action.data.data };
      return updateObject(state, { items: updatedData });
    case MACHINE_MODELS_META_DATA:
      return updateObject(state, { allMachineModels: action.data.items });
    case MACHINE_MODEL_PERIPHERALS:
      return updateObject(state, {
        machineModelPeripherals: action.data,
      });
    case MACHINE_MODEL_IMAGES:
      return updateObject(state, { allImages: action.data.items });

    case FORM_STATE_OF_MACHINE_MODELS:
      return updateObject(state, { formState: action.data });

    default:
      return state;
  }
};
