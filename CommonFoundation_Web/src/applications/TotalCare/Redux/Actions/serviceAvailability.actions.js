import { toast } from "react-toastify";
import {
  globalSystemConstants,
  serviceAvailabilityConstants,
} from "../../Constants";
import { success, failure, custom } from "./utilities";
import { customToast } from "../../../../shared/utility";
import { GENERIC_CRUD } from "../../../../system/global-enums";
import { serviceAvailabilityService } from "../../Services";

const {
  COMPONENT_NAME,
  SERVICE_AVAILABILITY_ALL_SERVICES,
  SERVICE_AVAILABILITY_ALL_ORGANIZATIONS,
  SERVICE_AVAILABILITY_ALL_SERVICE_POINTS,
  SERVICE_AVAILABILITY_ALL_SERVICE_GROUPS,
  SERVICE_AVAILABILITY_SERVICE_UPTIME_PER_DAY,
  SERVICE_AVAILABILITY_SERVICE_POINT_SERVICE_UPTIME_PER_DAY,
  SERVICE_POINT_SERVICE_PER_DAY_UPDATE_IN_REDUX,
  SERVICE_PER_DAY_UPDATE_IN_REDUX,
} = serviceAvailabilityConstants;

const { RETRIEVE_All, EXPORT_ALL } = GENERIC_CRUD;

function getAllItems(data) {
  return (dispatch) => {
    dispatch(
      custom(
        COMPONENT_NAME + RETRIEVE_All,
        globalSystemConstants.SPINNER_ACTIVATE
      )
    );
    serviceAvailabilityService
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
    serviceAvailabilityService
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
    serviceAvailabilityService.getAllOrganizations().then(
      (response) => {
        dispatch({
          type: SERVICE_AVAILABILITY_ALL_ORGANIZATIONS,
          data: response,
        });
      },
      (error) => {
        dispatch(
          failure(error, RETRIEVE_All + SERVICE_AVAILABILITY_ALL_ORGANIZATIONS)
        );
        customToast(error, toast.TYPE.ERROR);
      }
    );
  };
}

function getAllServicePoints() {
  return (dispatch) => {
    serviceAvailabilityService.getAllServicePoints().then(
      (response) => {
        dispatch({
          type: SERVICE_AVAILABILITY_ALL_SERVICE_POINTS,
          data: response,
        });
      },
      (error) => {
        dispatch(
          failure(error, RETRIEVE_All + SERVICE_AVAILABILITY_ALL_SERVICE_POINTS)
        );
        customToast(error, toast.TYPE.ERROR);
      }
    );
  };
}

function getAllServiceGroups() {
  return (dispatch) => {
    serviceAvailabilityService.getAllServiceGroups().then(
      (response) => {
        dispatch({
          type: SERVICE_AVAILABILITY_ALL_SERVICE_GROUPS,
          data: response,
        });
      },
      (error) => {
        dispatch(
          failure(error, RETRIEVE_All + SERVICE_AVAILABILITY_ALL_SERVICE_GROUPS)
        );
        customToast(error, toast.TYPE.ERROR);
      }
    );
  };
}

function getAllServices() {
  return (dispatch) => {
    serviceAvailabilityService.getAllServices().then(
      (response) => {
        dispatch({ type: SERVICE_AVAILABILITY_ALL_SERVICES, data: response });
      },
      (error) => {
        dispatch(
          failure(error, RETRIEVE_All + SERVICE_AVAILABILITY_ALL_SERVICES)
        );
        customToast(error, toast.TYPE.ERROR);
      }
    );
  };
}

function getServiceUptimePerDay(data, id) {
  return (dispatch) => {
    dispatch(
      custom(
        COMPONENT_NAME + SERVICE_AVAILABILITY_SERVICE_UPTIME_PER_DAY,
        globalSystemConstants.SPINNER_ACTIVATE
      )
    );
    serviceAvailabilityService
      .getServiceUptimePerDay(data, id)
      .then(
        (response) => {
          dispatch({
            type: SERVICE_AVAILABILITY_SERVICE_UPTIME_PER_DAY,
            data: response,
          });
        },
        (error) => {
          dispatch(
            failure(
              error,
              RETRIEVE_All + SERVICE_AVAILABILITY_SERVICE_UPTIME_PER_DAY
            )
          );
          customToast(error, toast.TYPE.ERROR);
        }
      )
      .finally(() => {
        dispatch(
          custom(
            COMPONENT_NAME + SERVICE_AVAILABILITY_SERVICE_UPTIME_PER_DAY,
            globalSystemConstants.SPINNER_DIACTIVATE
          )
        );
      });
  };
}

function getServicePointServiceUptimePerDay(data, id) {
  return (dispatch) => {
    dispatch(
      custom(
        COMPONENT_NAME +
          SERVICE_AVAILABILITY_SERVICE_POINT_SERVICE_UPTIME_PER_DAY,
        globalSystemConstants.SPINNER_ACTIVATE
      )
    );
    serviceAvailabilityService
      .getServicePointServiceUptimePerDay(data, id)
      .then(
        (response) => {
          dispatch({
            type: SERVICE_AVAILABILITY_SERVICE_POINT_SERVICE_UPTIME_PER_DAY,
            data: response,
          });
        },
        (error) => {
          dispatch(
            failure(
              error,
              RETRIEVE_All +
                SERVICE_AVAILABILITY_SERVICE_POINT_SERVICE_UPTIME_PER_DAY
            )
          );
          customToast(error, toast.TYPE.ERROR);
        }
      )
      .finally(() => {
        dispatch(
          custom(
            COMPONENT_NAME +
              SERVICE_AVAILABILITY_SERVICE_POINT_SERVICE_UPTIME_PER_DAY,
            globalSystemConstants.SPINNER_DIACTIVATE
          )
        );
      });
  };
}

function setServiceUptimePerDay(data) {
  return (dispatch) => {
    dispatch(custom(data, SERVICE_PER_DAY_UPDATE_IN_REDUX));
  };
}

function setServicePointServiceUptimePerDay(data) {
  return (dispatch) => {
    dispatch(custom(data, SERVICE_POINT_SERVICE_PER_DAY_UPDATE_IN_REDUX));
  };
}

export const serviceAvailabilityActions = {
  getAllItems,
  resetAllExportItems,
  getAllItemsForExport,
  getAllServices,
  getAllOrganizations,
  getAllServicePoints,
  getAllServiceGroups,
  getServiceUptimePerDay,
  getServicePointServiceUptimePerDay,
  setServiceUptimePerDay,
  setServicePointServiceUptimePerDay,
};
