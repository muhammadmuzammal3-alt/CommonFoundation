import { toast } from "react-toastify";
import {
  globalSystemConstants,
  servicePointAvailabilityConstants,
} from "../../Constants";
import { success, failure, custom } from "./utilities";
import { customToast } from "../../../../shared/utility";
import { GENERIC_CRUD } from "../../../../system/global-enums";
import { servicePointAvailabilityService } from "../../Services";

const {
  COMPONENT_NAME,
  SERVICE_POINT_AVAILABILITY_ALL_SERVICES,
  SERVICE_POINT_AVAILABILITY_ALL_ORGANIZATIONS,
  SERVICE_POINT_AVAILABILITY_ALL_SERVICE_POINTS,
  SERVICE_POINT_AVAILABILITY_ALL_SERVICE_GROUPS,
} = servicePointAvailabilityConstants;

const { RETRIEVE_All, EXPORT_ALL } = GENERIC_CRUD;

function getAllItems(data) {
  return (dispatch) => {
    dispatch(
      custom(
        COMPONENT_NAME + RETRIEVE_All,
        globalSystemConstants.SPINNER_ACTIVATE
      )
    );
    servicePointAvailabilityService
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
    servicePointAvailabilityService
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
    servicePointAvailabilityService.getAllOrganizations().then(
      (response) => {
        dispatch({
          type: SERVICE_POINT_AVAILABILITY_ALL_ORGANIZATIONS,
          data: response,
        });
      },
      (error) => {
        dispatch(
          failure(
            error,
            RETRIEVE_All + SERVICE_POINT_AVAILABILITY_ALL_ORGANIZATIONS
          )
        );
        customToast(error, toast.TYPE.ERROR);
      }
    );
  };
}

function getAllServicePoints() {
  return (dispatch) => {
    servicePointAvailabilityService.getAllServicePoints().then(
      (response) => {
        dispatch({
          type: SERVICE_POINT_AVAILABILITY_ALL_SERVICE_POINTS,
          data: response,
        });
      },
      (error) => {
        dispatch(
          failure(
            error,
            RETRIEVE_All + SERVICE_POINT_AVAILABILITY_ALL_SERVICE_POINTS
          )
        );
        customToast(error, toast.TYPE.ERROR);
      }
    );
  };
}

function getAllServiceGroups() {
  return (dispatch) => {
    servicePointAvailabilityService.getAllServiceGroups().then(
      (response) => {
        dispatch({
          type: SERVICE_POINT_AVAILABILITY_ALL_SERVICE_GROUPS,
          data: response,
        });
      },
      (error) => {
        dispatch(
          failure(
            error,
            RETRIEVE_All + SERVICE_POINT_AVAILABILITY_ALL_SERVICE_GROUPS
          )
        );
        customToast(error, toast.TYPE.ERROR);
      }
    );
  };
}

function getAllServices() {
  return (dispatch) => {
    servicePointAvailabilityService.getAllServices().then(
      (response) => {
        dispatch({
          type: SERVICE_POINT_AVAILABILITY_ALL_SERVICES,
          data: response,
        });
      },
      (error) => {
        dispatch(
          failure(error, RETRIEVE_All + SERVICE_POINT_AVAILABILITY_ALL_SERVICES)
        );
        customToast(error, toast.TYPE.ERROR);
      }
    );
  };
}

export const servicePointAvailabilityActions = {
  getAllItems,
  resetAllExportItems,
  getAllItemsForExport,
  getAllServices,
  getAllOrganizations,
  getAllServicePoints,
  getAllServiceGroups,
};
