import { updateObject } from "../../shared/utility";
import { userPreferencesConstant, globalConstants } from "../../constants";
import { getItemFromStorage } from "../../system";

const { USER_DETAILS, TRANSLATIONS } = userPreferencesConstant;

const locale = getItemFromStorage("locale") || "en";
const pageSize =
  getItemFromStorage("pageSize") || process.env.REACT_APP_PAGE_SIZE;
const translation = JSON.parse(getItemFromStorage("translation")) || {};

const initialState = {
  locale,
  pageSize,
  translation: translation,
  dateFormat: null,
  decimalSeparator: "",
  thousandSeparator: "",
};

// default reducer i.e. ux manupilation
export const userPreferences = (state = initialState, action) => {
  switch (action.type) {
    case USER_DETAILS + globalConstants.SUCCESS:
      return updateObject(state, {
        locale: action.data.items.preferences.locale,
        pageSize: action.data.items.preferences.pageSize,
        dateFormat: action.data.items.dateFormat,
        decimalSeparator: action.data.items.decimalSeparator,
        thousandSeparator: action.data.items.thousandSeparator,
      });
    case TRANSLATIONS + globalConstants.SUCCESS:
      return updateObject(state, {
        translation: action.data,
      });
    default:
      return state;
  }
};
