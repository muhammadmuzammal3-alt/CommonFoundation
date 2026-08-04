import { failure, custom } from "./utilities";
import { toast } from "react-toastify";
import { GENERIC_CRUD } from "../../../../system";
import { dashboardService } from "../../Services";
import { customToast } from "../../../../shared";
import { globalSystemConstants, dashboardConstants } from "../../Constants";

const { COMPONENT_NAME, ALL_CONSOLES_DATA, REFRESH_CONSOLE_DATA } =
  dashboardConstants;
const { RETRIEVE_All } = GENERIC_CRUD;

function getAllConsolesData() {
  return (dispatch) => {
    dispatch(
      custom(
        COMPONENT_NAME + RETRIEVE_All + ALL_CONSOLES_DATA,
        globalSystemConstants.SPINNER_ACTIVATE
      )
    );
    dashboardService
      .getAllConsolesData()
      .then(
        (response) => {
          dispatch(setAllConsolesData(response.items));
        },
        (error) => {
          dispatch(failure(error, ALL_CONSOLES_DATA));
        }
      )
      .finally(() => {
        dispatch(
          custom(
            COMPONENT_NAME + RETRIEVE_All + ALL_CONSOLES_DATA,
            globalSystemConstants.SPINNER_DIACTIVATE
          )
        );
      });
  };
}

function getRefreshConsoleData(id) {
  return (dispatch) => {
    dispatch(
      custom(
        COMPONENT_NAME + RETRIEVE_All + REFRESH_CONSOLE_DATA + id,
        globalSystemConstants.SPINNER_ACTIVATE
      )
    );
    dashboardService
      .getRefreshConsoleData(id)
      .then(
        (response) => {
          dispatch(setRefreshConsoleData(response));
        },
        (error) => {
          dispatch(failure(error, RETRIEVE_All + REFRESH_CONSOLE_DATA));
          customToast(error, toast.TYPE.ERROR);
        }
      )
      .finally(() => {
        dispatch(
          custom(
            COMPONENT_NAME + RETRIEVE_All + REFRESH_CONSOLE_DATA + id,
            globalSystemConstants.SPINNER_DIACTIVATE
          )
        );
      });
  };
}

function setAllConsolesData(data) {
  return (dispatch) => {
    dispatch(custom(data, ALL_CONSOLES_DATA));
  };
}

function setRefreshConsoleData(data) {
  return (dispatch) => {
    dispatch(custom(data, REFRESH_CONSOLE_DATA));
  };
}

function updateConsoleViewTypePreference(consoleId, viewTypeId) {
  return () => {
    dashboardService
      .updateConsoleViewTypePreference(consoleId, viewTypeId)
      .then((response) => {
        console.log(response);
      });
  };
}

function updateConsoleOrderPreference(data) {
  return () => {
    dashboardService.updateConsoleOrderPreference(data);
  };
}

export const dashboardActions = {
  getAllConsolesData,
  getRefreshConsoleData,
  setAllConsolesData,
  setRefreshConsoleData,
  updateConsoleViewTypePreference,
  updateConsoleOrderPreference,
};
