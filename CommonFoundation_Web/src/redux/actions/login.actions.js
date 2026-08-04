import { toast } from "react-toastify";
import i18next from "i18next";
import { customToast } from "../../shared/utility";
import { loginConstants, globalSystemConstants } from "../../constants";
import { authService } from "../../services";
import { success, failure, custom } from "./utilities";
import { userPreferencesActions } from "./index";

// this action is called when user click on login
function login(userData) {
  return (dispatch) => {
    dispatch(
      custom(loginConstants.LOGIN, globalSystemConstants.SPINNER_ACTIVATE)
    );
    authService
      .login(userData)
      .then(
        (response) => {
          dispatch(userPreferencesActions.getUserDetails());
          dispatch(success(response, loginConstants.LOGIN));
        },
        (error) => {
          customToast(error, toast.TYPE.ERROR);
          dispatch(failure(error, loginConstants.LOGIN));
        }
      )
      .finally(() => {
        dispatch(
          custom(loginConstants.LOGIN, globalSystemConstants.SPINNER_DIACTIVATE)
        );
      });
  };
}

function emailVerification(queryParam) {
  return (dispatch) => {
    dispatch(
      custom(loginConstants.LOGIN, globalSystemConstants.SPINNER_ACTIVATE)
    );
    authService
      .emailVerification(queryParam)
      .then(
        (response) => {
          dispatch(success(response, loginConstants.LOGIN));
        },
        (error) => {
          customToast(error, toast.TYPE.ERROR);
          dispatch(failure(error, loginConstants.LOGIN));
          dispatch({ type: "EMAIL_VERIFIED", data: false });
        }
      )
      .finally(() => {
        dispatch(
          custom(loginConstants.LOGIN, globalSystemConstants.SPINNER_DIACTIVATE)
        );
      });
  };
}

function reSendEmailVerification(id) {
  return (dispatch) => {
    dispatch(
      custom(loginConstants.LOGIN, globalSystemConstants.SPINNER_ACTIVATE)
    );
    authService
      .reSendEmailVerification(id)
      .then(
        () => {
          const message = i18next.t("email_send");
          customToast(message, toast.TYPE.SUCCESS);
        },
        (error) => {
          customToast(error, toast.TYPE.ERROR);
        }
      )
      .finally(() => {
        dispatch(
          custom(loginConstants.LOGIN, globalSystemConstants.SPINNER_DIACTIVATE)
        );
      });
  };
}

function changePassword(Data) {
  return (dispatch) => {
    dispatch(
      custom(loginConstants.LOGIN, globalSystemConstants.SPINNER_ACTIVATE)
    );
    authService
      .changePassword(Data)
      .then(
        () => {
          dispatch({ type: loginConstants.LOGIN, data: true });
        },
        (error) => {
          customToast(error, toast.TYPE.ERROR);
          dispatch(failure(error, loginConstants.LOGIN));
        }
      )
      .finally(() => {
        dispatch(
          custom(loginConstants.LOGIN, globalSystemConstants.SPINNER_DIACTIVATE)
        );
      });
  };
}
function resetPassword(email) {
  return (dispatch) => {
    dispatch(
      custom(loginConstants.LOGIN, globalSystemConstants.SPINNER_ACTIVATE)
    );
    authService
      .resetPassword(email)
      .then(
        () => {
          const message = i18next.t("email_send");
          customToast(message, toast.TYPE.SUCCESS);
        },
        (error) => {
          customToast(error, toast.TYPE.ERROR);
        }
      )
      .finally(() => {
        dispatch(
          custom(loginConstants.LOGIN, globalSystemConstants.SPINNER_DIACTIVATE)
        );
      });
  };
}

function clearUserData() {
  return authService.logout();
}

function logout() {
  return clearUserData();
}

export const loginActions = {
  login,
  clearUserData,
  logout,
  emailVerification,
  resetPassword,
  changePassword,
  reSendEmailVerification,
};
