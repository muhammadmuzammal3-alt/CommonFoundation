import moment from "moment";
import i18next from "i18next";
import store from "../system/store";
import { toast, Slide } from "react-toastify";
import { systemActions } from "../redux/actions";
import { SERVER_TRANSLATION_KEYS, getItemFromStorage } from "../system";

export const updateObject = (oldObject, updatedProperties) => ({
  ...oldObject,
  ...updatedProperties,
});

export const customToast = (
  AllErrorMessages,
  type = toast.TYPE.INFO,
  time = 4000,
  position = toast.POSITION.TOP_RIGHT
) => {
  const options = {
    autoClose: time,
    type,
    hideProgressBar: true,
    position,
    pauseOnHover: true,
    transition: Slide,
    className: "primary",
  };
  if (Array.isArray(AllErrorMessages)) {
    AllErrorMessages.forEach((message) => {
      if (SERVER_TRANSLATION_KEYS.includes(message)) {
        toast(i18next.t(message), options);
      }
    });
  } else {
    toast(i18next.t(AllErrorMessages), options);
  }
};

export const deleteMessageToast = (
  message,
  type = toast.TYPE.INFO,
  time = 4000,
  position = toast.POSITION.TOP_RIGHT
) => {
  const options = {
    autoClose: time,
    type,
    hideProgressBar: true,
    position,
    pauseOnHover: true,
    transition: Slide,
    className: "custom-tost-color",
  };
  toast(i18next.t(message), options);
};

export const fileName = (componentName) => {
  const today = new Date();
  const fileName = `${componentName}_${today.getFullYear()}-${
    today.getMonth() + 1 < 10 ? "0" : ""
  }${today.getMonth() + 1}-${
    today.getDate() < 10 ? "0" : ""
  }${today.getDate()}_${today.getHours() < 10 ? "0" : ""}${today.getHours()}-${
    today.getMinutes() < 10 ? "0" : ""
  }${today.getMinutes()}`;

  return fileName;
};

export const currentDate = () => {
  const today = new Date();
  const currentDate = `${today.getFullYear()}-${
    today.getMonth() + 1 < 10 ? "0" : ""
  }${today.getMonth() + 1}-${
    today.getDate() < 10 ? "0" : ""
  }${today.getDate()}  ${today.getHours() < 10 ? "0" : ""}${today.getHours()}-${
    today.getMinutes() < 10 ? "0" : ""
  }${today.getMinutes()}`;

  return currentDate;
};

export const headerTitle = (
  componentName,
  itemName,
  isEdit,
  isView,
  isMultiEdit = false
) => {
  const title = !isView
    ? isEdit
      ? `${i18next.t(componentName)} - ${i18next.t("edit")} - ${itemName}`
      : isMultiEdit
      ? `${i18next.t(componentName)} - ${i18next.t("bulk_edit")}`
      : `${i18next.t(componentName)} - ${i18next.t("add_new")}`
    : `${i18next.t(componentName)} - ${i18next.t("view")} - ${itemName}`;
  return title;
};

export const customDeleteToast = (response, singleTitle, multiTitle) => {
  if (response.deleted === response.total) {
    const message = `${
      response.total === 1 ? i18next.t(singleTitle) : i18next.t(multiTitle)
    }${i18next.t("has_been_deleted")}`;
    customToast(message, toast.TYPE.SUCCESS);
  } else {
    const message = `${
      response.total - response.deleted + i18next.t("out_of") + response.total
    }${i18next.t("multi_delete")}`;
    deleteMessageToast(message, toast.TYPE.SUCCESS);
  }
};

export const setColumnPreferencesUtility = (
  SCREEN_PREFERENCES,
  SCREEN_ID,
  USER_ID,
  VISIBLE_COLUMNS,
  COLUMN_HEADERS,
  changeOrder,
  setHeaderExport,
  setHeaders
) => {
  const header = [];
  const NewScreenPreferences = [...SCREEN_PREFERENCES];
  const object = {
    //Object to post in order to save column preferences
    userId: USER_ID,
    screenId: SCREEN_ID,
    columnNames: VISIBLE_COLUMNS,
  };

  // eslint-disable-next-line no-restricted-syntax
  for (const i in NewScreenPreferences) {
    if (NewScreenPreferences[i].screenId === SCREEN_ID) {
      NewScreenPreferences[i].columnNames = VISIBLE_COLUMNS;
      break; //  Stop this loop, we found it!
    }
  }
  if (changeOrder) {
    store.dispatch(systemActions.setColumnOrder(object)); // Save column order in Redux
  } else {
    VISIBLE_COLUMNS.forEach((columnName) => {
      COLUMN_HEADERS.forEach((column) => {
        if (column.id === columnName) {
          header.push(column);
        }
      });
    });

    // update table local headers

    setHeaders([...header]); //Update column Headers for export
    store.dispatch(systemActions.setColumnPreferences(object)); // Save column order on Server
  }
  store.dispatch(systemActions.updateColumnPreferences(NewScreenPreferences));

  // This set the column order for export PDF/Excel
  const exportArr = [];
  VISIBLE_COLUMNS.forEach((h) => {
    COLUMN_HEADERS.forEach((column) => {
      if (column.id === h) {
        exportArr.push({
          label: i18next.t(column.Header),
          key: column.accessor,
        });
      }
    });
  });
  setHeaderExport(exportArr);
};

export const initialColumnPreferencesUtility = (
  SCREEN_PREFERENCES,
  SCREEN_ID,
  COLUMN_HEADERS,
  setHeaders
) => {
  const ColumnPreferencesArray = [];
  const ColumnPreferencesName = [];
  const ScreenTableHeaders = [];

  SCREEN_PREFERENCES.forEach((Screen) => {
    if (Screen.screenId === SCREEN_ID) {
      if (Screen.columnNames.length > 0) {
        Screen.columnNames.forEach((columnId) => {
          //Render Columns according to user own preferences
          if (Screen.allowedColumns.includes(columnId)) {
            //check if specific column is allowed for this user
            COLUMN_HEADERS.forEach((column) => {
              if (column.id === columnId) {
                ColumnPreferencesArray.push(column);
                ColumnPreferencesName.push(column.id);
              }
            });
          }
        });
      }
      //update headers
      COLUMN_HEADERS.forEach((column) => {
        if (Screen.allowedColumns.includes(column.id)) {
          ScreenTableHeaders.push(column);
        }
      });
    }
  });

  //  Update Redux
  store.dispatch(
    systemActions.setScreenColumnPreferences([...ColumnPreferencesName])
  );
  store.dispatch(systemActions.setScreenColumnHeaders([...ScreenTableHeaders]));
  //  Update local Table
  setHeaders(ColumnPreferencesArray);
};

export const exportPdfUtility = (
  itemsPDF,
  headerExport,
  filterExpression,
  componentName
) => {
  const dataToSend = {};
  dataToSend.template = {
    shortid: process.env.REACT_APP_JS_REPORT_TABLE_EXPORT,
  };
  dataToSend.data = {
    header: headerExport,
    data: itemsPDF,
    date: currentDate(),
    appliedFilter:
      filterExpression === null || filterExpression === ""
        ? " isActive == true"
        : filterExpression,
    title: componentName,
  };
  store.dispatch(systemActions.exportPdf(dataToSend, fileName(componentName)));
};

export const UTCToDateFormat = (date) => {
  let dateFormat = getItemFromStorage("dateFormat");
  return moment.unix(date).format(dateFormat.toUpperCase());
};

export const TimestampToDateFormat = (date) => {
  let dateFormat = getItemFromStorage("dateFormat");
  return moment(date).format(dateFormat.toUpperCase());
};

export const UTCToDateTimeFormat = (date) => {
  let dateFormat = getItemFromStorage("dateFormat");
  return moment(date).format(`${dateFormat.toUpperCase()} HH:mm:ss`);
};
export const UTCToDateTimeFormatAudit = (date) => {
  let dateFormat = getItemFromStorage("dateFormat");
  return moment.unix(date).format(`${dateFormat.toUpperCase()} HH:mm:ss`);
};

export const dateFormatToUTC = (date)=> {
  let dateFormat = getItemFromStorage("dateFormat");
  return moment(date, dateFormat.toUpperCase()).format("X");
}

export const UTCToStandardDateFormat = (date) => {
  return moment.unix(date).format("YYYY-MM-DD");
};

export const TSInputUtility = (input,setInput)=> {
  var nStr = input.target.value + '';
  // eslint-disable-next-line
  nStr = nStr.replace(/\,/g, "");
  let x = nStr.split('.');
  let x1 = x[0];  // Integer value
  let x2 = x.length > 1 ? '.' + x[1] : ''; // Decimal value
  var rgx = /(\d+)(\d{3})/;
  while (rgx.test(x1)) {
    // eslint-disable-next-line
    x1 = x1.replace(rgx, '$1' + ',' + '$2');
  }
  setInput(x1 + x2)
}

export const TSOutputUtility = (input)=>{
  let thousandSeparator = getItemFromStorage("thousandSeparator");
  let decimalSeparator = getItemFromStorage("decimalSeparator");

  var nStr = input + '';
  let x = nStr.split('.');
  let x1 = x[0]; // Integer value
  let x2 = x.length > 1 ? decimalSeparator + x[1] : ''; // Decimal value
  var rgx = /(\d+)(\d{3})/;
  while (rgx.test(x1)) {
    // eslint-disable-next-line
    x1 = x1.replace(rgx, '$1' + thousandSeparator + '$2');
  }
  return x1 + x2;
}