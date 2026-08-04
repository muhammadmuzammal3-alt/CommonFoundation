import { toast } from "react-toastify";
import { customToast } from "../../shared/utility";
import {
  success,
  failure,
} from "../../applications/CommonFoundation/Redux/Actions/utilities";
import { userPreferencesService } from "../../services";
import { userPreferencesConstant } from "../../applications/CommonFoundation/Constants";
import { setItemToStorage } from "../../system";

const { USER_DETAILS, TRANSLATIONS } = userPreferencesConstant;

function getUserDetails() {
  return (dispatch) => {
    userPreferencesService.getUserDetails().then(
      (response) => {
        dispatch(success(response, USER_DETAILS));
      },
      (error) => {
        dispatch(failure(error, USER_DETAILS));
        customToast(error, toast.TYPE.ERROR);
      }
    );
  };
}

function getTranslations() {
  return (dispatch) => {
    userPreferencesService.getTranslations().then(
      (response) => {
        setItemToStorage("translation", JSON.stringify(response.items));
        dispatch(success(response.items, TRANSLATIONS));
      },
      (error) => {
        dispatch(failure(error, TRANSLATIONS));
      }
    );
  };
}

export const userPreferencesActions = {
  getUserDetails,
  getTranslations,
};
