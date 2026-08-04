import { globalSystemConstants } from "../../constants";
import { containerService } from "../../services";
import { custom } from "./utilities";

function setSelectedScreen(data) {
  return (dispatch) => {
    dispatch(custom(data, globalSystemConstants.SELECTED_SCREEN));
  };
}

function setCurrentFavouritesList(data) {
  return (dispatch) => {
    dispatch(custom(data, globalSystemConstants.CURRENT_FAVOURITES_LIST));
  };
}

function saveScreenInFavouritesList(userId, screenId) {
  return (dispatch) => {
    containerService.saveScreenInFavouritesList(userId, screenId).then(
      (response) => { },
      (error) => { }
    );
  };
}

function removeScreenFromFavouritesList(userId, screenId) {
  return (dispatch) => {
    containerService.removeScreenFromFavouritesList(userId, screenId).then(
      (response) => { },
      (error) => { }
    );
  };
}

export const containerActions = {
  setSelectedScreen,
  setCurrentFavouritesList,
  saveScreenInFavouritesList,
  removeScreenFromFavouritesList,
};
