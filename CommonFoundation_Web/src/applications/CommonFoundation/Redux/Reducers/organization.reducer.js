import { updateObject } from "../../../../shared";
import { GENERIC_CRUD } from "../../../../system";
import { globalConstants, organizationConstants } from "../../Constants";

// getting the component name and default actions name from defined constants via decomposition
const {
  COMPONENT_NAME,
  ORGANIZATION_ID,
  ALL_DATE_FORMATS,
  ORGANIZATION_META_DATA,
  ALL_THOUSANDS_SEPARATOR,
  FORM_STATE_OF_ORGANIZATION,
  ORGANIZATION_RELATED_CONTACT,
  COMMUNICATION_CHANNEL_SMS,
  COMMUNICATION_CHANNEL_EMAIL,
  COMMUNICATION_CHANNEL_VIBER,
} = organizationConstants;

const { CREATE, UPDATE, RETRIEVE_All, DELETE, EXPORT_ALL } = GENERIC_CRUD;

// default state
const initialState = {
  contact: [],
  allDateFormats: [],
  allOrganizations: [],
  allThousandSeparator: [],
  organizationId: null,

  formState: {
    name: "",
    email: "",
    allowedDomains: "",
    dateFormat: null,
    decimalSeparator: null,
    organizationType: null,
    thousandSeparator: null,
    communicationChannelEmail: {
      port: "",
      username: "",
      password: "",
      smtpServer: "",
      senderEmail: "",
      connectionSecurity: null,
      isEmailAlertActive: false,
      userSecureAuthentication: false,
    },
    communicationChannelSms: {
      url: "",
      apiKey: "",
      encoding: null,
      jsonTemplate: "",
      isSmsAlertActive: false,
    },
    communicationChannelViber: {
      url: "",
      apiKey: "",
      smsUrl: "",
      providerName: "",
      jsonTemplate: "",
      fallBackToSms: false,
      smsJsonTemplate: "",
      isViberAlertActive: false,
    },
  },

  items: [],
  allItemsForExport: [],
  numberOfPages: 0,
  total: 0,
  currentPage: 0,
};

// manupilating the state based on actions and returning the state
export const organization = (state = initialState, action) => {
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
    case ORGANIZATION_META_DATA:
      return updateObject(state, { allOrganizations: action.data.items });
    case ALL_DATE_FORMATS:
      return updateObject(state, { allDateFormats: action.data.items });
    case ALL_THOUSANDS_SEPARATOR:
      return updateObject(state, { allThousandSeparator: action.data.items });
    case FORM_STATE_OF_ORGANIZATION:
      return updateObject(state, { formState: action.data });

    case ORGANIZATION_RELATED_CONTACT:
      return updateObject(state, { contact: action.data });
    case `${ORGANIZATION_RELATED_CONTACT}${CREATE}`:
      const newItem = [...state.contact];
      newItem.push(action.data);
      return updateObject(state, { contact: newItem });
    case `${ORGANIZATION_RELATED_CONTACT}${UPDATE}`:
      const updatedItem = [...state.contact];
      const itemIndex = updatedItem.findIndex((x) => x.id === action.data.id);
      updatedItem[itemIndex] = {
        ...updatedItem[itemIndex],
        ...action.data,
      };
      return updateObject(state, { contact: updatedItem });
    case "DELETE_CONTACT":
      const updateContact = [...state.contact].filter(
        (x) => x.id !== action.data
      );
      return updateObject(state, {
        contact: updateContact,
      });
    case ORGANIZATION_ID:
      return updateObject(state, { organizationId: action.data });
    case COMMUNICATION_CHANNEL_SMS:
      return updateObject(state, {
        formState: {
          ...state.formState,
          communicationChannelSms: action.data,
        },
      });
    case COMMUNICATION_CHANNEL_EMAIL:
      return updateObject(state, {
        formState: {
          ...state.formState,
          communicationChannelEmail: action.data,
        },
      });
    case COMMUNICATION_CHANNEL_VIBER:
      return updateObject(state, {
        formState: {
          ...state.formState,
          communicationChannelViber: action.data,
        },
      });
    default:
      return state;
  }
};
