import { globalSystemConstants } from "../../constants";
import { updateObject } from "../../shared/utility";

const initialState = {
  selectedScreen: null,
  currentFavouritesList: [],
};
// default reducer i.e. ux manupilation
export const container = (state = initialState, action) => {
  switch (action.type) {
    case globalSystemConstants.SELECTED_SCREEN:
      return updateObject(state, {
        selectedScreen: action.data,
      });
    case globalSystemConstants.CURRENT_FAVOURITES_LIST:
      return updateObject(state, {
        currentFavouritesList: action.data,
      });
    default:
      return state;
  }
};