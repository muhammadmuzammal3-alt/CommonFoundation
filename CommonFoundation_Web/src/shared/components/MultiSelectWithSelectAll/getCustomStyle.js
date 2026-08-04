export const getCustomStyle = (zIndexValue) => {
  return {
    container: (provided) => ({
      ...provided,
      ":hover": {
        borderColor: "#4ce1b6 !important",
        boxShadow: "#4ce1b6 !important",
      },
      "z-index": 10,
      ":enabled": {
        borderColor: "#4ce1b6 !important",
        boxShadow: "#4ce1b6 !important",
      },
    }),
    control: (provided, state) => ({
      ...provided,
      border: "1px solid #f2f4f7 !important",
      "z-index": 10,
      ":hover": {
        borderColor: "#4ce1b6 !important",
        boxShadow: "#4ce1b6 !important",
      },
      ":focus": {
        borderColor: "#4ce1b6 !important",
        boxShadow: "#4ce1b6 !important",
      },
    }),
    menuPortal: (base) => ({ ...base, zIndex: `${zIndexValue} !important` }),
    menu: (provided) => ({ ...provided, zIndex: `${zIndexValue} !important` }),
    input: (provided, state) => ({
      ...provided,
      margin: "0px",
      paddingTop: "0px",
      paddingBottom: "0px",
    }),
  };
};
