import {
  CHANGE_SIDEBAR_VISIBILITY,
  CHANGE_MOBILE_SIDEBAR_VISIBILITY,
  REPORT_DETAIL
} from "../actions/sidebarActions";

const initialState = {
  show: false,
  collapse: false,
  reportDetail: null
};

const sidebarReducer = (state = initialState, action) => {
  switch (action.type) {
    case CHANGE_SIDEBAR_VISIBILITY:
      return { ...state, collapse: !state.collapse };
    case CHANGE_MOBILE_SIDEBAR_VISIBILITY:
      return { ...state, show: !state.show };
    case REPORT_DETAIL:
      return { ...state, reportDetail: action.data };
    default:
      return state;
  }
};

export default sidebarReducer;
