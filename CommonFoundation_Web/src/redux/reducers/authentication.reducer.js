import { updateObject } from "../../shared/utility";
import { loginConstants, globalConstants } from "../../constants";
import {
  getItemFromStorage,
  decryptObject,
  getDecryptPayload,
} from "../../system";

// initializing the token from the browser
const payload = getDecryptPayload();

const encryptedColumnPreferences =
  getItemFromStorage(process.env.REACT_APP_USER_COLUMN_PREFERENCES) || "";
const colPreferences = decryptObject(encryptedColumnPreferences);

const token = payload.token || "";
const privilidges = payload.user && payload.user.screenPriviliges;
const screenPreferences = payload.user && payload.user.screenPreferences;
const columnPreferences = colPreferences;
const applicationsList = payload.user && payload.user.allowedApplications;
const userId = (payload.user && payload.user.id) || 0;
const userName = (payload.user && payload.user.userName) || "";
const reports = payload.user && payload.user.reports;
const isUnixforUser = payload.isUnixforUser;

// default state
const initialState = {
  isAuthenticated: token.length > 0,
  isPasswordChanged: false,
  isEmailedVerified: true,
  userId,
  userName,
  jwt: token,
  applicationsList: applicationsList ? applicationsList : [],
  privilidges: privilidges ? privilidges : [],
  screenPreferences: screenPreferences ? screenPreferences : [],
  columnPreferences: columnPreferences ? columnPreferences : [],
  reports: reports ? reports : [],
  isUnixforUser: isUnixforUser ? isUnixforUser : false,
};

// manupilating the state based on actions and returning the state
export const authentication = (state = initialState, action) => {
  switch (action.type) {
    case loginConstants.LOGIN + globalConstants.SUCCESS:
      return updateObject(state, {
        userName: action.data.user.userName,
        userId: action.data.user.id,
        jwt: action.data.token,
        isAuthenticated: true,
        applicationsList: action.data.user.allowedApplications,
        privilidges: action.data.user.screenPriviliges,
        screenPreferences: action.data.user.screenPreferences,
        columnPreferences: action.data.user.columnPreferences,
        reports: action.data.user.reports,
        isUnixforUser: action.data.isUnixforUser,
      });
    case loginConstants.LOGIN + globalConstants.FAILURE:
      return updateObject(state, {
        userName: "",
        jwt: "",
        isAuthenticated: false,
        privilidges: [],
        applicationsList: [],
        screenPreferences: [],
        columnPreferences: [],
        reports: [],
        isUnixforUser: false,
      });
    case loginConstants.LOGIN:
      return updateObject(state, { isPasswordChanged: action.data });
    case loginConstants.EMAIL_VERIFIED:
      return updateObject(state, { isEmailedVerified: action.data });
    case globalConstants.ALL_REPORTS + globalConstants.SUCCESS:
      return updateObject(state, { reports: action.data.items });
    default:
      return state;
  }
};
