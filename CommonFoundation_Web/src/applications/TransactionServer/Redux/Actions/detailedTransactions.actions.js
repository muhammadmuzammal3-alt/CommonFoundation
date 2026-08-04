import { toast } from "react-toastify";
import {
    globalSystemConstants,
    detailedTransactionsConstants,
} from "../../Constants";
import { success, failure, custom } from "./utilities";
import { customToast } from "../../../../shared/utility";
import { GENERIC_CRUD } from "../../../../system/global-enums";
import { detailedTransactionsService } from "../../Services";

const { COMPONENT_NAME, ALL_BRANCHES, ALL_PRODUCTS } = detailedTransactionsConstants;
const { RETRIEVE_All, EXPORT_ALL } = GENERIC_CRUD;

function resetAllExportItems() {
    return (dispatch) => {
        dispatch(failure(null, EXPORT_ALL, COMPONENT_NAME));
    };
}

function getAllItems(data) {
    return (dispatch) => {
        dispatch(
            custom(
                COMPONENT_NAME + RETRIEVE_All,
                globalSystemConstants.SPINNER_ACTIVATE
            )
        );
        detailedTransactionsService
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
        detailedTransactionsService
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

function getAllBranches() {
    return (dispatch) => {
        detailedTransactionsService.allBranches().then(
            (response) => {
                dispatch({ type: ALL_BRANCHES, data: response });
            },
            (error) => {
                dispatch(failure(error, RETRIEVE_All + ALL_BRANCHES));
                customToast(error, toast.TYPE.ERROR);
            }
        );
    };
}

function getAllProducts() {
    return (dispatch) => {
        detailedTransactionsService.allProducts().then(
            (response) => {
                dispatch({ type: ALL_PRODUCTS, data: response });
            },
            (error) => {
                dispatch(failure(error, RETRIEVE_All + ALL_PRODUCTS));
                customToast(error, toast.TYPE.ERROR);
            }
        );
    };
}

export const detailedTransactionsActions = {
    getAllItems,
    resetAllExportItems,
    getAllItemsForExport,
    getAllBranches,
    getAllProducts,
};
