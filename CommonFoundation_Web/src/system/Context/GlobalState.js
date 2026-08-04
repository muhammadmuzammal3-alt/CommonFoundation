import React, { createContext, useReducer } from "react";
import AppReducer from "./AppReducer";

const initialState = {
  screenName: "",
  screenPriviliges: null,
  screenElementPrivilidges: [],
};

export const GlobalContext = createContext(initialState);
export const GlobalProvider = ({ children }) => {
  const [state, dispatch] = useReducer(AppReducer, initialState);

  function changeScreenName(name) {
    dispatch({
      type: "CHANGE_SCREEN",
      payload: name,
    });
  }
  function changeScreenPrivilidges(data) {
    dispatch({
      type: "CHANGE_SCREEN_PRIVILIDGES",
      payload: data,
    });
  }
  function changePrivilidges(data) {
    dispatch({
      type: "CHANGE_SCREEN_ELEMENT_PRIVILIDGES",
      payload: data,
    });
  }
  return (
    <GlobalContext.Provider
      value={{
        screenName: state.screenName,
        screenPriviliges: state.screenPriviliges,
        screenElementPrivilidges: state.screenElementPrivilidges,
        changeScreenName,
        changeScreenPrivilidges,
        changePrivilidges,
      }}
    >
      {children}
    </GlobalContext.Provider>
  );
};
