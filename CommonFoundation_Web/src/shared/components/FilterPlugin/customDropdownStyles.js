export const customStyles = {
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
};

export const getCustomStyles = (index) => {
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
    menuPortal: (base) => ({
      ...base,
      zIndex: `${100000 - index} !important`,
    }),
    menu: (provided) => ({
      ...provided,
      zIndex: `${100000 - index} !important`,
    }),
  };
};
