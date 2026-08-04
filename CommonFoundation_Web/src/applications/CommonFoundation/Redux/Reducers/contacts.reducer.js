import { updateObject } from "../../../../shared";
import { GENERIC_CRUD } from "../../../../system";
import { globalConstants, contactsConstants } from "../../Constants";

// getting the component name and default actions name from defined constants via decomposition

const {
  COMPONENT_NAME,
  ALL_CONTACTS,
  FORM_STATE_OF_CONTACTS,
  CONTACTS_ALL_CONTACT_TYPES,
  CONTATCS_RELATED_LOCATIONS,
  CONTACTS_RELATED_SERVICE_POINTS,
  CONTACTS_RELATED_SERVICE_POINT_GROUPS,
  SELECTED_CONTACT_ID,
  IS_CONTACT_ASSOCIATED,
  ASSOCIATED_CONTACT_COUNT,
} = contactsConstants;

const { CREATE, UPDATE, RETRIEVE_All, DELETE, EXPORT_ALL } = GENERIC_CRUD;

// default state
const initialState = {
  allContacts: [],
  allContactTypes: [],
  locations: [],
  servicePoints: [],
  servicePointGroups: [],

  selectedContactId: null,
  isContactAssociatedValue: true,
  associatedContactCount: null,

  formState: {
    name: "",
    surname: "",
    email: "",
    mobile: "",
    telephone: "",
    contactTypes: [],
    organizations: [],
    status: false,
  },

  items: [],
  allItemsForExport: [],
  numberOfPages: 0,
  total: 0,
  currentPage: 0,
};

// manupilating the state based on actions and returning the state

export const contacts = (state = initialState, action) => {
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

    case ALL_CONTACTS:
      return updateObject(state, { allContacts: action.data.items });
    case CONTACTS_ALL_CONTACT_TYPES:
      return updateObject(state, { allContactTypes: action.data.items });
    case CONTATCS_RELATED_LOCATIONS:
      return updateObject(state, { locations: action.data });
    case CONTACTS_RELATED_SERVICE_POINTS:
      return updateObject(state, { servicePoints: action.data });
    case CONTACTS_RELATED_SERVICE_POINT_GROUPS:
      return updateObject(state, { servicePointGroups: action.data });
    case FORM_STATE_OF_CONTACTS:
      return updateObject(state, { formState: action.data });

    case SELECTED_CONTACT_ID:
      return updateObject(state, { selectedContactId: action.data });
    case IS_CONTACT_ASSOCIATED:
      return updateObject(state, { isContactAssociatedValue: action.data });
    case ASSOCIATED_CONTACT_COUNT:
      return updateObject(state, { associatedContactCount: action.data });

    default:
      return state;
  }
};
