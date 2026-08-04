import { toast } from "react-toastify";
import i18next from "i18next";
import { request, success, failure, custom } from "./utilities";
import { customToast, customDeleteToast } from "../../../../shared";
import { systemActions } from "./index";
import { GENERIC_CRUD } from "../../../../system";
import { catalogueConfigurationService } from "../../Services";
import { globalSystemConstants, catalogueConfigurationConstants } from "../../Constants";

const { COMPONENT_NAME, ALL_CATALOGUE_CONFIGURATION } = catalogueConfigurationConstants;
const { CREATE, UPDATE, RETRIEVE_All, DELETE, EXPORT_ALL } = GENERIC_CRUD;

// get all item
function getAllItems(pageSize, pageIndex, sortBy, filterExpression) {
    return (dispatch) => {
        dispatch(request("", RETRIEVE_All, COMPONENT_NAME));
        dispatch(
            custom(
                COMPONENT_NAME + RETRIEVE_All,
                globalSystemConstants.SPINNER_ACTIVATE
            )
        );
        catalogueConfigurationService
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
        catalogueConfigurationService
            .addItem(data)
            .then(
                (response) => {
                    const message = i18next.t("catalogueConfiguration") + i18next.t("has_been_added");
                    customToast(message, toast.TYPE.SUCCESS);
                    dispatch(success(response, CREATE, COMPONENT_NAME));
                    dispatch(systemActions.isModalFormVisible(false));
                    dispatch(getAllItems(pageSize, index, sortBy, filterExpression));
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
        catalogueConfigurationService
            .deleteItem(id)
            .then(
                (response) => {
                    const message =
                        i18next.t("catalogueConfiguration") + i18next.t("has_been_deleted");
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
    const { pageSize, sortBy, index, filterExpression } = gridState;
    return (dispatch) => {
        dispatch(
            custom(
                COMPONENT_NAME + RETRIEVE_All,
                globalSystemConstants.SPINNER_ACTIVATE
            )
        );
        catalogueConfigurationService
            .deleteMultiItems(data)
            .then(
                (response) => {
                    customDeleteToast(response, "catalogueConfiguration", "catalogueConfigurations");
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
        catalogueConfigurationService
            .updateItem(id, data)
            .then(
                (response) => {
                    const message =
                        i18next.t("catalogueConfiguration") + i18next.t("has_been_updated");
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
// get all items
function getAllItemsForExport(pageSize, pageIndex, sortBy, filterExpression) {
    return (dispatch) => {
        dispatch(custom(EXPORT_ALL, globalSystemConstants.SPINNER_ACTIVATE));
        catalogueConfigurationService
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
        catalogueConfigurationService
            .deleteAllSelectedItems(data, filterExpression)
            .then(
                (response) => {
                    const message = `${response.deleted + i18next.t("of") + response.total
                        } ${response.total === 1
                            ? i18next.t("catalogueConfiguration")
                            : i18next.t("catalogueConfigurations")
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
function getAllCatalogueConfiguration() {
    return (dispatch) => {
        catalogueConfigurationService.allCatalogueConfiguration().then(
            (response) => {
                dispatch({ type: ALL_CATALOGUE_CONFIGURATION, data: response });
            },
            (error) => {
                dispatch(failure(error, RETRIEVE_All + ALL_CATALOGUE_CONFIGURATION));
                customToast(error, toast.TYPE.ERROR);
            }
        );
    };
}
export const catalogueConfigurationActions = {
    getAllItems,
    addItem,
    deleteItem,
    deleteMultiItems,
    updateItem,
    getAllItemsForExport,
    getAllCatalogueConfiguration,
    resetAllExportItems,
    deleteAllSelectedItems,
};
