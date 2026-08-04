// All Shared Reducers
import themeReducer from "./themeReducer";
import rtlReducer from "./rtlReducer";
import sidebarReducer from "./sidebarReducer";
import customizerReducer from "./customizerReducer";
import { authentication } from "./authentication.reducer";
import { container } from "./container.reducer";
import { system } from "./system.reducer";
import { globalData } from "./global.reducer";
import { userPreferences } from "./userPreferences.reducer";

// All Reducers related to Common Foundation Application.
import CommonFoundationReducers from "../../applications/CommonFoundation/Redux/Reducers";

// All Reducers related to Common Foundation Application.
import TransactionServerReducers from "../../applications/TransactionServer/Redux/Reducers";

// All Reducers related to Total Care Application.
import TotalCareReducers from "../../applications/TotalCare/Redux/Reducers";

// All Reducers related to Reports Manager Application.
import ReportsManagerReducers from "../../applications/ReportsManager/Redux/Reducers"

export default {
  themeReducer,
  rtlReducer,
  sidebarReducer,
  customizerReducer,
  authentication,
  container,
  system,
  globalData,
  userPreferences,
  ...CommonFoundationReducers,
  ...TransactionServerReducers,
  ...TotalCareReducers,
  ...ReportsManagerReducers,
};
