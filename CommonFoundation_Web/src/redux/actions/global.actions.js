import { toast } from "react-toastify";
import { globalConstants } from "../../applications/CommonFoundation/Constants";
import {
  success,
  failure,
} from "../../applications/CommonFoundation/Redux/Actions/utilities";
import { customToast } from "../../shared/utility";
import { GENERIC_CRUD } from "../../system";
import { globalService } from "../../applications/CommonFoundation/Services";

const { ACTIVATION_REASONS, ALL_REPORTS} = globalConstants;

const { RETRIEVE_All } = GENERIC_CRUD;

// Get all Inactivation Reasons
function allInactivationReasons() {
  return (dispatch) => {
    globalService.allInactivationReasons().then(
      (response) => {
        dispatch(success(response, RETRIEVE_All + ACTIVATION_REASONS));
      },
      (error) => {
        dispatch(failure(error, RETRIEVE_All + ACTIVATION_REASONS));
        customToast(error, toast.TYPE.ERROR);
      }
    );
  };
}

// Get all Reports
function getAllReports() {
  return (dispatch) => {
    globalService.getAllReports().then(
      (response) => {
        dispatch(success(response, ALL_REPORTS));
      },
      (error) => {
        dispatch(failure(error, ALL_REPORTS));
        customToast(error, toast.TYPE.ERROR);
      }
    );
  };
}

export const globalActions = {
  allInactivationReasons,
  getAllReports,
};
