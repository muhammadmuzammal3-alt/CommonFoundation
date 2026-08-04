/* eslint-disable no-mixed-operators */
import { combineReducers, createStore, applyMiddleware, compose } from "redux";
import thunkMiddleware from "redux-thunk";
import AllReducers from "../redux/reducers/index";
const {
  themeReducer,
  rtlReducer,
  customizerReducer,
  sidebarReducer,
  ...AllRemainingReducers
} = AllReducers;

const reducer = combineReducers({
  theme: themeReducer,
  rtl: rtlReducer,
  customizer: customizerReducer,
  sidebar: sidebarReducer,
  ...AllRemainingReducers,
});

const composeEnhancers =
  (window.__REDUX_DEVTOOLS_EXTENSION_COMPOSE__ &&
    window.__REDUX_DEVTOOLS_EXTENSION_COMPOSE__({
      trace: true,
      traceLimit: 25,
    })) ||
  compose;

const store = createStore(
  reducer,
  composeEnhancers(applyMiddleware(thunkMiddleware))
);

export default store;
