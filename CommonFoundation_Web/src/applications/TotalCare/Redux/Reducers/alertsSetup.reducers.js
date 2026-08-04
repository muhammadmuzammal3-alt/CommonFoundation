import { updateObject } from "../../../../shared";
import { GENERIC_CRUD } from "../../../../system";
import { globalConstants, alertsSetupConstants } from "../../Constants";

// getting the component name and default actions name from defined constants via decomposition
const {
  COMPONENT_NAME,
  ALERTS_SETUP_ID,
  ALERT_MODAL_DATA,
  REMINDER_MODAL_DATA,
  UPDATE_REMINDER_TABLE,
  FORM_STATE_OF_ALERTS_SETUP,
  ALL_TEMPLATES_BY_ORGANIZATION,
  ALL_GLOBAL_MESSAGE_WITH_OUT_INFO,
} = alertsSetupConstants;

const { CREATE, RETRIEVE_All, EXPORT_ALL } = GENERIC_CRUD;

// default state
const initialState = {
  formState: {
    code: "",
    description: "",
    organizations: [],
    isAlertActive: true,

    severityIds: [],
    globalMessages: [],
    globalCategories: [],
    opperationalStatusIds: [],

    servicePoints: [],
    servicePointGroups: [],

    emails: "",
    users: [],
    userRoles: [],
    userGroups: [],
    contactTypesIds: [],

    notification: {
      sendNotification: true,
      uponTriggered: 1,
      triggerAfter: "",
      ignoreAlert: false,
      ignoreAlertTime: "",
      alertWorkingScheduleId: 1,
      sendNotificationInActive: false,
      notificationAlertTemplate: [],
    },
    reminders: [],
  },

  alertModalData: null,
  reminderModalData: null,
  allTemplates: [],
  alertsSetupId: null,
  allGlobalMessage: [],

  items: [],
  allItemsForExport: [],
  numberOfPages: 0,
  total: 0,
  currentPage: 0,
};

// manupilating the state based on actions and returning the state
export const alertsSetup = (state = initialState, action) => {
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

    case ALL_GLOBAL_MESSAGE_WITH_OUT_INFO:
      return updateObject(state, { allGlobalMessage: action.data.items });
    case ALL_TEMPLATES_BY_ORGANIZATION:
      return updateObject(state, { allTemplates: action.data.items });
    case ALERT_MODAL_DATA:
      return updateObject(state, { alertModalData: action.data });
    case REMINDER_MODAL_DATA:
      return updateObject(state, { reminderModalData: action.data });
    case ALERTS_SETUP_ID:
      return updateObject(state, { alertsSetupId: action.data });
    case FORM_STATE_OF_ALERTS_SETUP:
      return updateObject(state, { formState: action.data });
    case UPDATE_REMINDER_TABLE:
      let updatedReminders = [...state.formState.reminders];
      let index = updatedReminders.findIndex(
        (reminder) => reminder.id === action.data.id
      );
      if (index !== -1) {
        updatedReminders[index] = { ...action.data };
      } else {
        updatedReminders.push({ ...action.data });
      }
      let object = { ...state.formState, reminders: [...updatedReminders] };
      return updateObject(state, { formState: object });
    default:
      return state;
  }
};
