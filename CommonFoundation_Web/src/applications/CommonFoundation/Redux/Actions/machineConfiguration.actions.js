import { toast } from "react-toastify";
import i18next from "i18next";
import { request, success, failure, custom } from "./utilities";
import { customToast, customDeleteToast } from "../../../../shared";
import { systemActions } from "./index";
import { GENERIC_CRUD } from "../../../../system";
import { machineConfigurationService } from "../../Services";
import {
  globalSystemConstants,
  machineConfigurationConstants,
} from "../../Constants";

const {
  COMPONENT_NAME,
  MACHINE_CONFIGURATION_META_DATA,
  MACHINE_CONFIGURATION_PERIPHERALS,
  MACHINE_CONFIGURATION_IMAGES,
  MACHINE_CONFIGURATION_DETAIL,
  MACHINE_CONFIGURATION_IMAGES_ALL,
} = machineConfigurationConstants;
const { CREATE, UPDATE, RETRIEVE_All, DELETE, EXPORT_ALL } = GENERIC_CRUD;
// get all item
function getAllItems(pageSize, pageIndex, sortBy, filterExpression) {
  return (dispatch) => {
    dispatch(
      custom(
        COMPONENT_NAME + RETRIEVE_All,
        globalSystemConstants.SPINNER_ACTIVATE
      )
    );
    machineConfigurationService
      .allItems(pageSize, pageIndex, sortBy, filterExpression)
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
// creating a new item
function addItem(data, gridState) {
  const { pageSize, index, sortBy, filterExpression } = gridState;
  return (dispatch) => {
    dispatch(request(data, CREATE, COMPONENT_NAME));
    dispatch(
      custom(
        COMPONENT_NAME + CREATE + UPDATE,
        globalSystemConstants.SPINNER_ACTIVATE
      )
    );
    machineConfigurationService
      .addItem(data)
      .then(
        (response) => {
          const message =
            i18next.t("machine_configuration") + i18next.t("has_been_added");
          dispatch(getAllItems(pageSize, index, sortBy, filterExpression));
          customToast(message, toast.TYPE.SUCCESS);
          dispatch(success(response, CREATE, COMPONENT_NAME));
          dispatch(systemActions.isModalFormVisible(false));
        },
        (error) => {
          customToast(error, toast.TYPE.ERROR);
        }
      )
      .finally(() => {
        dispatch(
          custom(
            COMPONENT_NAME + CREATE + UPDATE,
            globalSystemConstants.SPINNER_DIACTIVATE
          )
        );
      });
  };
}
// delete item
function deleteItem(id) {
  return (dispatch) => {
    dispatch(request(id, DELETE, COMPONENT_NAME));
    dispatch(
      custom(
        COMPONENT_NAME + RETRIEVE_All,
        globalSystemConstants.SPINNER_ACTIVATE
      )
    );
    machineConfigurationService
      .deleteItem(id)
      .then(
        (response) => {
          const message =
            i18next.t("machine_configuration") + i18next.t("has_been_deleted");
          customToast(message, toast.TYPE.SUCCESS);
          dispatch(success({ response, id }, DELETE, COMPONENT_NAME));
        },
        (error) => {
          customToast(error, toast.TYPE.ERROR);
          dispatch(custom(error, DELETE, COMPONENT_NAME));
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
function deleteMultiItems(data, gridState) {
  const { index, sortBy, pageSize, filterExpression } = gridState;

  return (dispatch) => {
    // dispatch(request(id, DELETE, COMPONENT_NAME));
    dispatch(
      custom(
        COMPONENT_NAME + RETRIEVE_All,
        globalSystemConstants.SPINNER_ACTIVATE
      )
    );
    machineConfigurationService
      .deleteMultiItems(data)
      .then(
        (response) => {
          customDeleteToast(
            response,
            "machine_configuration",
            "machine_configurations"
          );
          dispatch(success(response, DELETE, COMPONENT_NAME));
          dispatch(getAllItems(pageSize, index, sortBy, filterExpression));
          dispatch(systemActions.selectedRows([]));
        },
        (error) => {
          customToast(error, toast.TYPE.ERROR);
          dispatch(custom(error, DELETE, COMPONENT_NAME));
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
// update the item
function updateItem(id, data, gridState) {
  const { pageSize, index, sortBy, filterExpression } = gridState;

  return (dispatch) => {
    dispatch(request(id, UPDATE, COMPONENT_NAME));
    dispatch(
      custom(
        COMPONENT_NAME + CREATE + UPDATE,
        globalSystemConstants.SPINNER_ACTIVATE
      )
    );
    machineConfigurationService
      .updateItem(id, data)
      .then(
        (response) => {
          const message =
            i18next.t("machine_configuration") + i18next.t("has_been_updated");
          customToast(message, toast.TYPE.SUCCESS);
          dispatch(getAllItems(pageSize, index, sortBy, filterExpression));
          dispatch(systemActions.isModalFormVisible(false));
          dispatch(success({ response, data, id }, UPDATE, COMPONENT_NAME));
        },
        (error) => {
          customToast(error, toast.TYPE.ERROR);
        }
      )
      .finally(() => {
        dispatch(
          custom(
            COMPONENT_NAME + CREATE + UPDATE,
            globalSystemConstants.SPINNER_DIACTIVATE
          )
        );
      });
  };
}
function getAllMachineConfigurations() {
  return (dispatch) => {
    machineConfigurationService.allMachineConfigurations().then(
      (response) => {
        dispatch({ type: MACHINE_CONFIGURATION_META_DATA, data: response });
      },
      (error) => {
        dispatch(
          failure(error, RETRIEVE_All + MACHINE_CONFIGURATION_META_DATA)
        );
        customToast(error, toast.TYPE.ERROR);
      }
    );
  };
}
function resetAllExportItems() {
  return (dispatch) => {
    dispatch(failure(null, EXPORT_ALL, COMPONENT_NAME));
  };
}
function getAllItemsForExport(pageSize, pageIndex, sortBy, filterExpression) {
  return (dispatch) => {
    // dispatch(request("", RETRIEVE_All, COMPONENT_NAME));
    dispatch(custom(EXPORT_ALL, globalSystemConstants.SPINNER_ACTIVATE));
    machineConfigurationService
      .allItems(pageSize, pageIndex, sortBy, filterExpression)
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
// delete everything that is selected
function deleteAllSelectedItems(data, regrex) {
  const { pageSize, index, sortBy, filterExpression } = regrex;

  return (dispatch) => {
    dispatch(
      custom(
        COMPONENT_NAME + RETRIEVE_All,
        globalSystemConstants.SPINNER_ACTIVATE
      )
    );
    machineConfigurationService
      .deleteAllSelectedItems(data, filterExpression)
      .then(
        (response) => {
          const message = `${response.deleted + i18next.t("of") + response.total
            } ${response.total === 1
              ? i18next.t("machine_configuration")
              : i18next.t("machine_configuration")
            }${i18next.t("has_been_deleted")}`;
          dispatch(getAllItems(pageSize, index, sortBy, filterExpression));
          customToast(message, toast.TYPE.SUCCESS);
          dispatch(success(response, DELETE, COMPONENT_NAME));
        },
        (error) => {
          customToast(error, toast.TYPE.ERROR);
          dispatch(custom(error, DELETE, COMPONENT_NAME));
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
function getMachineConfigurationPeripherals(id) {
  return (dispatch) => {
    dispatch(
      custom(
        COMPONENT_NAME + RETRIEVE_All + MACHINE_CONFIGURATION_PERIPHERALS,
        globalSystemConstants.SPINNER_ACTIVATE
      )
    );
    machineConfigurationService
      .getMachineConfigurationPeripherals(id)
      .then(
        (response) => {
          dispatch({
            type: MACHINE_CONFIGURATION_PERIPHERALS,
            data: response.items,
          });
        },
        (error) => {
          dispatch(
            failure(error, RETRIEVE_All + MACHINE_CONFIGURATION_PERIPHERALS)
          );
          customToast(error, toast.TYPE.ERROR);
        }
      )
      .finally(() => {
        dispatch(
          custom(
            COMPONENT_NAME + RETRIEVE_All + MACHINE_CONFIGURATION_PERIPHERALS,
            globalSystemConstants.SPINNER_DIACTIVATE
          )
        );
      });
  };
}
function setMachineConfigurationPeripherals(data) {
  return (dispatch) => {
    dispatch(custom(data, MACHINE_CONFIGURATION_PERIPHERALS));
  };
}
function getMachineModelPeripheral(id) {
  return (dispatch) => {
    machineConfigurationService.getMachineModelPeripheral(id).then(
      (response) => {
        dispatch({
          type: MACHINE_CONFIGURATION_PERIPHERALS,
          data: response.items,
        });
      },
      (error) => {
        dispatch(
          failure(error, RETRIEVE_All + MACHINE_CONFIGURATION_PERIPHERALS)
        );
        customToast(error, toast.TYPE.ERROR);
      }
    );
  };
}
function getMachineConfigurationImages(id) {
  return (dispatch) => {
    dispatch(
      custom(
        COMPONENT_NAME + RETRIEVE_All + MACHINE_CONFIGURATION_IMAGES,
        globalSystemConstants.SPINNER_ACTIVATE
      )
    );
    machineConfigurationService
      .getMachineConfigurationImages(id)
      .then(
        (response) => {
          dispatch({
            type: MACHINE_CONFIGURATION_IMAGES,
            data: response.items,
          });
        },
        (error) => {
          dispatch(failure(error, RETRIEVE_All + MACHINE_CONFIGURATION_IMAGES));
          customToast(error, toast.TYPE.ERROR);
        }
      )
      .finally(() => {
        dispatch(
          custom(
            COMPONENT_NAME + RETRIEVE_All + MACHINE_CONFIGURATION_IMAGES,
            globalSystemConstants.SPINNER_DIACTIVATE
          )
        );
      });
  };
}
function getMachineConfigurationDetail(id) {
  return (dispatch) => {
    dispatch(
      custom(
        COMPONENT_NAME + RETRIEVE_All + MACHINE_CONFIGURATION_DETAIL,
        globalSystemConstants.SPINNER_ACTIVATE
      )
    );
    machineConfigurationService
      .getMachineConfigurationDetail(id)
      .then(
        (response) => {
          dispatch(systemActions.enableMachineConfigurationDropdown(false));
          dispatch({ type: MACHINE_CONFIGURATION_DETAIL, data: response });
        },
        (error) => {
          dispatch(failure(error, RETRIEVE_All + MACHINE_CONFIGURATION_DETAIL));
          customToast(error, toast.TYPE.ERROR);
        }
      )
      .finally(() => {
        dispatch(
          custom(
            COMPONENT_NAME + RETRIEVE_All + MACHINE_CONFIGURATION_DETAIL,
            globalSystemConstants.SPINNER_DIACTIVATE
          )
        );
      });
  };
}
function getAllMachineConfigurationImages(id) {
  return (dispatch) => {
    dispatch(
      custom(
        COMPONENT_NAME + RETRIEVE_All + MACHINE_CONFIGURATION_IMAGES_ALL,
        globalSystemConstants.SPINNER_ACTIVATE
      )
    );
    machineConfigurationService
      .getAllMachineConfigurationImages(id)
      .then(
        (response) => {
          dispatch({
            type: MACHINE_CONFIGURATION_IMAGES_ALL,
            data: response.items,
          });
        },
        (error) => {
          dispatch(
            failure(error, RETRIEVE_All + MACHINE_CONFIGURATION_IMAGES_ALL)
          );
          customToast(error, toast.TYPE.ERROR);
        }
      )
      .finally(() => {
        dispatch(
          custom(
            COMPONENT_NAME + RETRIEVE_All + MACHINE_CONFIGURATION_IMAGES_ALL,
            globalSystemConstants.SPINNER_DIACTIVATE
          )
        );
      });
  };
}
function setMachineConfigurationImages(data) {
  return (dispatch) => {
    dispatch(custom(data, MACHINE_CONFIGURATION_IMAGES));
  };
}
function resetMachineConfigurationDetail() {
  return (dispatch) => {
    dispatch(custom({}, MACHINE_CONFIGURATION_DETAIL));
  };
}
function resetAllMachineConfigurationImages() {
  return (dispatch) => {
    dispatch(custom([], MACHINE_CONFIGURATION_IMAGES_ALL));
  };
}
export const machineConfigurationActions = {
  getAllItems,
  addItem,
  deleteItem,
  updateItem,
  deleteMultiItems,
  getAllMachineConfigurations,
  resetAllExportItems,
  getAllItemsForExport,
  deleteAllSelectedItems,
  getMachineConfigurationPeripherals,
  setMachineConfigurationPeripherals,
  getMachineModelPeripheral,
  getMachineConfigurationImages,
  getAllMachineConfigurationImages,
  resetAllMachineConfigurationImages,
  setMachineConfigurationImages,
  getMachineConfigurationDetail,
  resetMachineConfigurationDetail,
};
