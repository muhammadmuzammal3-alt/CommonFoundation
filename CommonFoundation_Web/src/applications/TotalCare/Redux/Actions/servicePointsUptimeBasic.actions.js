import { toast } from "react-toastify";
import {
  globalSystemConstants,
  servicePointsUptimeBasicConstants,
} from "../../Constants";
import { success, failure, custom } from "./utilities";
import { customToast } from "../../../../shared/utility";
import { GENERIC_CRUD } from "../../../../system/global-enums";
import { servicePointsUptimeBasicService } from "../../Services";

const {
  COMPONENT_NAME,
  SP_UPTIME_BASIC_MESSAGES,
  MESSAGES_UPDATE_IN_REDUX,
  SP_UPTIME_BASIC_UPTIME_PER_DAY,
  UPTIME_PER_DAY_UPDATE_IN_REDUX,
  SP_UPTIME_BASIC_ALL_ORGANIZATIONS,
  SP_UPTIME_BASIC_ALL_SERVICE_POINTS,
  SP_UPTIME_BASIC_ALL_SERVICE_GROUPS,
} = servicePointsUptimeBasicConstants;

const { RETRIEVE_All, EXPORT_ALL } = GENERIC_CRUD;

function getAllItems(data) {
  return (dispatch) => {
    dispatch(
      custom(
        COMPONENT_NAME + RETRIEVE_All,
        globalSystemConstants.SPINNER_ACTIVATE
      )
    );
    servicePointsUptimeBasicService
      .allItems(data)
      .then(
        (response) => {
          dispatch(success(response, RETRIEVE_All, COMPONENT_NAME));
        },
        (error) => {
          dispatch(failure(error, RETRIEVE_All, COMPONENT_NAME));
          customToast(error, toast.TYPE.ERROR);
        }
      )
      .finally(() => {
        dispatch(
          custom(
            COMPONENT_NAME + RETRIEVE_All,
            globalSystemConstants.SPINNER_DIACTIVATE
          )
        );
      });
  };
}

function getAllItemsForExport(data) {
  return (dispatch) => {
    dispatch(custom(EXPORT_ALL, globalSystemConstants.SPINNER_ACTIVATE));
    servicePointsUptimeBasicService
      .allItems(data)
      .then(
        (response) => {
          dispatch(success(response, EXPORT_ALL, COMPONENT_NAME));
        },
        (error) => {
          dispatch(failure(error, EXPORT_ALL, COMPONENT_NAME));
          customToast(error, toast.TYPE.ERROR);
        }
      )
      .finally(() => {
        dispatch(custom(EXPORT_ALL, globalSystemConstants.SPINNER_DIACTIVATE));
      });
  };
}

function resetAllExportItems() {
  return (dispatch) => {
    dispatch(failure(null, EXPORT_ALL, COMPONENT_NAME));
  };
}

function getAllOrganizations() {
  return (dispatch) => {
    servicePointsUptimeBasicService.getAllOrganizations().then(
      (response) => {
        dispatch({ type: SP_UPTIME_BASIC_ALL_ORGANIZATIONS, data: response });
      },
      (error) => {
        dispatch(
          failure(error, RETRIEVE_All + SP_UPTIME_BASIC_ALL_ORGANIZATIONS)
        );
        customToast(error, toast.TYPE.ERROR);
      }
    );
  };
}

function getAllServicePoints() {
  return (dispatch) => {
    servicePointsUptimeBasicService.getAllServicePoints().then(
      (response) => {
        dispatch({ type: SP_UPTIME_BASIC_ALL_SERVICE_POINTS, data: response });
      },
      (error) => {
        dispatch(
          failure(error, RETRIEVE_All + SP_UPTIME_BASIC_ALL_SERVICE_POINTS)
        );
        customToast(error, toast.TYPE.ERROR);
      }
    );
  };
}

function getAllServiceGroups() {
  return (dispatch) => {
    servicePointsUptimeBasicService.getAllServiceGroups().then(
      (response) => {
        dispatch({ type: SP_UPTIME_BASIC_ALL_SERVICE_GROUPS, data: response });
      },
      (error) => {
        dispatch(
          failure(error, RETRIEVE_All + SP_UPTIME_BASIC_ALL_SERVICE_GROUPS)
        );
        customToast(error, toast.TYPE.ERROR);
      }
    );
  };
}

function getMessages(data, id) {
  return (dispatch) => {
    dispatch(
      custom(
        COMPONENT_NAME + SP_UPTIME_BASIC_MESSAGES,
        globalSystemConstants.SPINNER_ACTIVATE
      )
    );
    servicePointsUptimeBasicService
      .getMessages(data, id)
      .then(
        (response) => {
          dispatch({ type: SP_UPTIME_BASIC_MESSAGES, data: response });
        },
        (error) => {
          dispatch(failure(error, RETRIEVE_All + SP_UPTIME_BASIC_MESSAGES));
          customToast(error, toast.TYPE.ERROR);
        }
      )
      .finally(() => {
        dispatch(
          custom(
            COMPONENT_NAME + SP_UPTIME_BASIC_MESSAGES,
            globalSystemConstants.SPINNER_DIACTIVATE
          )
        );
      });
  };
}

function getUptimePerDay(data, id) {
  return (dispatch) => {
    dispatch(
      custom(
        COMPONENT_NAME + SP_UPTIME_BASIC_UPTIME_PER_DAY,
        globalSystemConstants.SPINNER_ACTIVATE
      )
    );
    servicePointsUptimeBasicService
      .getUptimePerDay(data, id)
      .then(
        (response) => {
          dispatch({ type: SP_UPTIME_BASIC_UPTIME_PER_DAY, data: response });
        },
        (error) => {
          dispatch(
            failure(error, RETRIEVE_All + SP_UPTIME_BASIC_UPTIME_PER_DAY)
          );
          customToast(error, toast.TYPE.ERROR);
        }
      )
      .finally(() => {
        dispatch(
          custom(
            COMPONENT_NAME + SP_UPTIME_BASIC_UPTIME_PER_DAY,
            globalSystemConstants.SPINNER_DIACTIVATE
          )
        );
      });
  };
}

function setUptimePerDay(data) {
  return (dispatch) => {
    dispatch(custom(data, UPTIME_PER_DAY_UPDATE_IN_REDUX));
  };
}

function setMessages(data) {
  return (dispatch) => {
    dispatch(custom(data, MESSAGES_UPDATE_IN_REDUX));
  };
}

export const servicePointsUptimeBasicActions = {
  getAllItems,
  getMessages,
  getUptimePerDay,
  resetAllExportItems,
  getAllItemsForExport,

  setMessages,
  setUptimePerDay,
  getAllOrganizations,
  getAllServicePoints,
  getAllServiceGroups,
};
