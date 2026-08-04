export default (state, action) => {
  switch (action.type) {
    case "CHANGE_SCREEN":
      return {
        ...state,
        screenName: action.payload,
      };
    case "CHANGE_SCREEN_PRIVILIDGES":
      return {
        ...state,
        screenPriviliges: action.payload,
      };
    case "CHANGE_SCREEN_ELEMENT_PRIVILIDGES":
      return {
        ...state,
        screenElementPrivilidges: action.payload,
      };

    default:
      return state;
  }
};
