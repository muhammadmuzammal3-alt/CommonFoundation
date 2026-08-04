import { toast } from "react-toastify";
import { success, failure, request } from "./utilities";
import { customToast } from "../../../../shared";
import { GENERIC_CRUD } from "../../../../system";
import { tcGlobalService } from "../../Services";

const { RETRIEVE_All } = GENERIC_CRUD;

// Get all holiday profiles
function getAllHolidayProfiles() {
  return (dispatch) => {
    tcGlobalService.allHolidayProfiles().then(
      (response) => {
        // update allHolidayProfiles state in holiday profile reducer of common foundation
        dispatch({ type: "HOLIDAY_PROFILES_META_DATA", data: response });
      },
      (error) => {
        dispatch(failure(error, RETRIEVE_All + "HOLIDAY_PROFILES_META_DATA"));
        customToast(error, toast.TYPE.ERROR);
      }
    );
  };
}

// Get all locations
function getAllLocations() {
  return (dispatch) => {
    tcGlobalService.getAllLocations().then(
      (response) => {
        // update allLocation state in location reducer of common foundation
        dispatch({ type: "LOCATION_META_DATA", data: response.items });
      },
      (error) => {
        dispatch(failure(error, RETRIEVE_All + "LOCATION_META_DATA"));
        customToast(error, toast.TYPE.ERROR);
      }
    );
  };
}

//  Get all machines
function getAllMachines() {
  return (dispatch) => {
    tcGlobalService.getAllMachines().then(
      (response) => {
        // update allMachine state in machine reducer of common foundation
        dispatch({ type: "MACHINE_META_DATA", data: response });
      },
      (error) => {
        dispatch(failure(error, RETRIEVE_All + "MACHINE_META_DATA"));
        customToast(error, toast.TYPE.ERROR);
      }
    );
  };
}

// Get all service groups
function getAllServiceGroups() {
  return (dispatch) => {
    tcGlobalService.allServiceGroups().then(
      (response) => {
        // update allServiceGroups state in service groups reducer of common foundation
        dispatch({ type: "SERVICE_GROUPS_META_DATA", data: response });
      },
      (error) => {
        dispatch(failure(error, RETRIEVE_All + "SERVICE_GROUPS_META_DATA"));
        customToast(error, toast.TYPE.ERROR);
      }
    );
  };
}

// Get all working schedules
function getAllWorkingSchedules() {
  return (dispatch) => {
    tcGlobalService.allWorkingSchedules().then(
      (response) => {
        // update allWorkingSchedule state in working schedule reducer of common foundation
        dispatch({ type: "WORKING_SCHEDULES_META_DATA", data: response });
      },
      (error) => {
        dispatch(failure(error, RETRIEVE_All + "WORKING_SCHEDULES_META_DATA"));
        customToast(error, toast.TYPE.ERROR);
      }
    );
  };
}

// Get all organizations
function getAllOrganizations() {
  return (dispatch) => {
    tcGlobalService.getAllOrganizations().then(
      (response) => {
        // update allOrganizations state in organization reducer of common foundation
        dispatch({ type: "ORGANIZATION_META_DATA", data: response });
      },
      (error) => {
        dispatch(failure(error, RETRIEVE_All + "ORGANIZATION_META_DATA"));
        customToast(error, toast.TYPE.ERROR);
      }
    );
  };
}

// Get all organizations
function getAllUsers() {
  return (dispatch) => {
    tcGlobalService.getAllUsers().then(
      (response) => {
        // update allOrganizations state in organization reducer of common foundation
        dispatch({ type: "USERS_META_DATA", data: response });
      },
      (error) => {
        dispatch(failure(error, RETRIEVE_All + "USERS_META_DATA"));
        customToast(error, toast.TYPE.ERROR);
      }
    );
  };
}

function getAllUserGroups() {
  return (dispatch) => {
    tcGlobalService.getAllUserGroups().then(
      (response) => {
        dispatch({ type: "USER_GROUPS_META_DATA", data: response });
      },
      (error) => {
        dispatch(failure(error, RETRIEVE_All + "USER_GROUPS_META_DATA"));
        customToast(error, toast.TYPE.ERROR);
      }
    );
  };
}

function getAllContactTypes() {
  return (dispatch) => {
    tcGlobalService.getAllContactTypes().then(
      (response) => {
        dispatch({ type: "CONTACTS_ALL_CONTACT_TYPES", data: response });
      },
      (error) => {
        dispatch(failure(error, RETRIEVE_All + "CONTACTS_ALL_CONTACT_TYPES"));
        customToast(error, toast.TYPE.ERROR);
      }
    );
  };
}

// Get all roles
function getAllRoles() {
  return (dispatch) => {
    dispatch(request(null, RETRIEVE_All + "_ROLES_META"));
    tcGlobalService.getAllRoles().then(
      (response) => {
        dispatch(success(response, RETRIEVE_All + "_ROLES_META"));
      },
      (error) => {
        dispatch(failure(error, RETRIEVE_All + "_ROLES_META"));
        customToast(error, toast.TYPE.ERROR);
      }
    );
  };
}

export const tcGlobalActions = {
  getAllHolidayProfiles,
  getAllLocations,
  getAllMachines,
  getAllServiceGroups,
  getAllWorkingSchedules,
  getAllOrganizations,
  getAllUsers,
  getAllRoles,
  getAllUserGroups,
  getAllContactTypes,
};
