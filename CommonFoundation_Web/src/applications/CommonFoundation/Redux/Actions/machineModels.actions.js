import i18next from "i18next";
import { toast } from "react-toastify";
import { systemActions } from "./index";
import { GENERIC_CRUD } from "../../../../system";
import { machineModelsService } from "../../Services";
import { request, success, failure, custom } from "./utilities";
import { customToast, customDeleteToast } from "../../../../shared";
import { globalSystemConstants, machineModelsConstants } from "../../Constants";

const {
  COMPONENT_NAME,
  MACHINE_MODEL_IMAGES,
  MACHINE_MODELS_META_DATA,
  MACHINE_MODEL_PERIPHERALS,
  FORM_STATE_OF_MACHINE_MODELS,
  UNIQUE_MACHINE_MODEL_PERIPHERALS,
} = machineModelsConstants;

const { CREATE, UPDATE, RETRIEVE_All, DELETE, EXPORT_ALL } = GENERIC_CRUD;

//get all item
function getAllItems(pageSize, pageIndex, sortBy, filterExpression) {
  return (dispatch) => {
    dispatch(request("", RETRIEVE_All, COMPONENT_NAME));
    dispatch(
      custom(
        COMPONENT_NAME + RETRIEVE_All,
        globalSystemConstants.SPINNER_ACTIVATE
      )
    );
    machineModelsService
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
//creating a new item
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
    machineModelsService
      .addItem(data)
      .then(
        (response) => {
          const message =
            i18next.t("machine_model") + i18next.t("has_been_added");
          customToast(message, toast.TYPE.SUCCESS);
          dispatch(getAllItems(pageSize, index, sortBy, filterExpression));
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
//delete item
function deleteItem(id) {
  return (dispatch) => {
    dispatch(request(id, DELETE, COMPONENT_NAME));
    dispatch(
      custom(
        COMPONENT_NAME + RETRIEVE_All,
        globalSystemConstants.SPINNER_ACTIVATE
      )
    );
    machineModelsService
      .deleteItem(id)
      .then(
        (response) => {
          const message =
            i18next.t("machine_model") + i18next.t("has_been_deleted");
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
  const { pageSize, index, filterExpression, sortBy } = gridState;
  return (dispatch) => {
    dispatch(
      custom(
        COMPONENT_NAME + RETRIEVE_All,
        globalSystemConstants.SPINNER_ACTIVATE
      )
    );
    machineModelsService
      .deleteMultiItems(data)
      .then(
        (response) => {
          customDeleteToast(response, "machine_model", "machine_models");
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
//update the item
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
    machineModelsService
      .updateItem(id, data)
      .then(
        (response) => {
          const message =
            i18next.t("machine_model") + i18next.t("has_been_updated");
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

function getAllMachineModels() {
  return (dispatch) => {
    machineModelsService.allMachineModels().then(
      (response) => {
        dispatch({ type: MACHINE_MODELS_META_DATA, data: response });
      },
      (error) => {
        dispatch(failure(error, RETRIEVE_All + MACHINE_MODELS_META_DATA));
        customToast(error, toast.TYPE.ERROR);
      }
    );
  };
}
//get all items
function getAllItemsForExport(pageSize, pageIndex, sortBy, filterExpression) {
  return (dispatch) => {
    dispatch(custom(EXPORT_ALL, globalSystemConstants.SPINNER_ACTIVATE));
    machineModelsService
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
function resetAllExportItems() {
  return (dispatch) => {
    dispatch(failure(null, EXPORT_ALL, COMPONENT_NAME));
  };
}
function getAllImages(id) {
  return (dispatch) => {
    dispatch(
      custom(
        COMPONENT_NAME + RETRIEVE_All + MACHINE_MODEL_IMAGES,
        globalSystemConstants.SPINNER_ACTIVATE
      )
    );
    machineModelsService
      .getAllImages(id)
      .then(
        (response) => {
          dispatch({ type: MACHINE_MODEL_IMAGES, data: response });
        },
        (error) => {
          dispatch(failure(error, RETRIEVE_All + MACHINE_MODEL_IMAGES));
          customToast(error, toast.TYPE.ERROR);
        }
      )
      .finally(() => {
        dispatch(
          custom(
            COMPONENT_NAME + RETRIEVE_All + MACHINE_MODEL_IMAGES,
            globalSystemConstants.SPINNER_DIACTIVATE
          )
        );
      });
  };
}
function resetAllImages() {
  return (dispatch) => {
    dispatch({ type: MACHINE_MODEL_IMAGES, data: { items: [] } });
  };
}
function deleteImage(data) {
  return (dispatch) => {
    dispatch(
      custom(
        COMPONENT_NAME + RETRIEVE_All + MACHINE_MODEL_PERIPHERALS,
        globalSystemConstants.SPINNER_ACTIVATE
      )
    );
    machineModelsService
      .deleteImage(data.id)
      .then(
        (response) => {
          const message = i18next.t("image") + i18next.t("has_been_deleted");
          customToast(message, toast.TYPE.SUCCESS);
          dispatch(getAllImages(data.machineModelId));
        },
        (error) => {
          customToast(error, toast.TYPE.ERROR);
        }
      )
      .finally(() => {
        dispatch(
          custom(
            COMPONENT_NAME + RETRIEVE_All + MACHINE_MODEL_PERIPHERALS,
            globalSystemConstants.SPINNER_DIACTIVATE
          )
        );
      });
  };
}
function getUniquePeripherals(id) {
  return (dispatch) => {
    dispatch(
      custom(
        COMPONENT_NAME + RETRIEVE_All + MACHINE_MODEL_PERIPHERALS,
        globalSystemConstants.SPINNER_ACTIVATE
      )
    );
    machineModelsService
      .getUniquePeripherals(id)
      .then(
        (response) => {
          dispatch({ type: UNIQUE_MACHINE_MODEL_PERIPHERALS, data: response });
        },
        (error) => {
          dispatch(
            failure(error, RETRIEVE_All + UNIQUE_MACHINE_MODEL_PERIPHERALS)
          );
          customToast(error, toast.TYPE.ERROR);
        }
      )
      .finally(() => {
        dispatch(
          custom(
            COMPONENT_NAME + RETRIEVE_All + MACHINE_MODEL_PERIPHERALS,
            globalSystemConstants.SPINNER_DIACTIVATE
          )
        );
      });
  };
}
function addMachineModelPeripherals(data) {
  return (dispatch) => {
    dispatch(
      custom(
        COMPONENT_NAME + "_" + MACHINE_MODEL_PERIPHERALS + CREATE + UPDATE,
        globalSystemConstants.SPINNER_ACTIVATE
      )
    );
    machineModelsService
      .addMachineModelPeripherals(data)
      .then(
        (response) => {
          const message = i18next.t("peripheral") + i18next.t("has_been_added");
          customToast(message, toast.TYPE.SUCCESS);
          dispatch(getAllPeripherals(data.machineModelId));
        },
        (error) => {
          customToast(error, toast.TYPE.ERROR);
        }
      )
      .finally(() => {
        dispatch(
          custom(
            COMPONENT_NAME + "_" + MACHINE_MODEL_PERIPHERALS + CREATE + UPDATE,
            globalSystemConstants.SPINNER_DIACTIVATE
          )
        );
      });
  };
}
function deleteMachineModelPeripherals(data) {
  return (dispatch) => {
    dispatch(
      custom(
        COMPONENT_NAME + RETRIEVE_All + MACHINE_MODEL_PERIPHERALS,
        globalSystemConstants.SPINNER_ACTIVATE
      )
    );
    machineModelsService
      .deleteMachineModelPeripherals(data.id)
      .then(
        (response) => {
          const message =
            i18next.t("peripheral") + i18next.t("has_been_deleted");
          customToast(message, toast.TYPE.SUCCESS);
          dispatch(getAllPeripherals(data.machineModelId));
        },
        (error) => {
          customToast(error, toast.TYPE.ERROR);
        }
      )
      .finally(() => {
        dispatch(
          custom(
            COMPONENT_NAME + RETRIEVE_All + MACHINE_MODEL_PERIPHERALS,
            globalSystemConstants.SPINNER_DIACTIVATE
          )
        );
      });
  };
}
function getAllPeripherals(id) {
  return (dispatch) => {
    dispatch(
      custom(
        COMPONENT_NAME + RETRIEVE_All + MACHINE_MODEL_PERIPHERALS,
        globalSystemConstants.SPINNER_ACTIVATE
      )
    );
    machineModelsService
      .getAllPeripherals(id)
      .then(
        (response) => {
          dispatch({ type: MACHINE_MODEL_PERIPHERALS, data: response.items });
        },
        (error) => {
          dispatch(failure(error, RETRIEVE_All + MACHINE_MODEL_PERIPHERALS));
          customToast(error, toast.TYPE.ERROR);
        }
      )
      .finally(() => {
        dispatch(
          custom(
            COMPONENT_NAME + RETRIEVE_All + MACHINE_MODEL_PERIPHERALS,
            globalSystemConstants.SPINNER_DIACTIVATE
          )
        );
      });
  };
}
function setMachineModelPeripherals(data) {
  return (dispatch) => {
    dispatch(custom(data, MACHINE_MODEL_PERIPHERALS));
  };
}
function filterMachineModelPeripherals(id, filterExpression) {
  return (dispatch) => {
    dispatch(
      custom(
        COMPONENT_NAME + RETRIEVE_All + MACHINE_MODEL_PERIPHERALS,
        globalSystemConstants.SPINNER_ACTIVATE
      )
    );
    machineModelsService
      .filterMachineModelPeripherals(id, filterExpression)
      .then(
        (response) => {
          dispatch({ type: MACHINE_MODEL_PERIPHERALS, data: response.items });
        },
        (error) => {
          dispatch(failure(error, RETRIEVE_All, COMPONENT_NAME));
          customToast(error, toast.TYPE.ERROR);
        }
      )
      .finally(() => {
        dispatch(
          custom(
            COMPONENT_NAME + RETRIEVE_All + MACHINE_MODEL_PERIPHERALS,
            globalSystemConstants.SPINNER_DIACTIVATE
          )
        );
      });
  };
}

//delete everything (machine model) that is selected
function deleteAllSelectedItems(data, regrex) {
  const { pageSize, index, sortBy, filterExpression } = regrex;

  return (dispatch) => {
    dispatch(
      custom(
        COMPONENT_NAME + RETRIEVE_All,
        globalSystemConstants.SPINNER_ACTIVATE
      )
    );
    machineModelsService
      .deleteAllSelectedItems(data, filterExpression)
      .then(
        (response) => {
          const message =
            response.deleted +
            i18next.t("of") +
            response.total +
            " " +
            (response.total === 1
              ? i18next.t("machine_model")
              : i18next.t("machine_models")) +
            i18next.t("has_been_deleted");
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

function setFormState(data) {
  return (dispatch) => {
    dispatch(custom(data, FORM_STATE_OF_MACHINE_MODELS));
  };
}

export const machineModelsActions = {
  getAllItems,
  addItem,
  deleteItem,
  deleteMultiItems,
  deleteAllSelectedItems,
  updateItem,
  getAllMachineModels,
  getAllItemsForExport,
  resetAllExportItems,

  getAllPeripherals,
  getUniquePeripherals,
  addMachineModelPeripherals,
  deleteMachineModelPeripherals,
  setMachineModelPeripherals,

  filterMachineModelPeripherals,
  getAllImages,
  deleteImage,
  resetAllImages,
  setFormState,
};
