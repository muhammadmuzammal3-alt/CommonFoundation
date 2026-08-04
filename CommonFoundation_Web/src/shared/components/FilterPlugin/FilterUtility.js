import { filterTypesOPTIONSConstant } from "../../../constants";

export const preDefineDateCalculation = (obj) => {
  let date = new Date();
  let startDate;
  let endDate;

  switch (obj.operator) {
    case filterTypesOPTIONSConstant.TODAY: {
      // today
      startDate = setStartDateUnixTimestamp(
        date.getDate(),
        date.getMonth(),
        date.getFullYear()
      );
      endDate = setEndDateUnixTimestamp(
        date.getDate(),
        date.getMonth(),
        date.getFullYear()
      );
      return `${obj.field} >= ${startDate} && ${obj.field} <= ${endDate}`;
    }
    case filterTypesOPTIONSConstant.YESTERDAY: {
      // yesterday
      let newDate = new Date(date.getFullYear(), date.getMonth(), 0).getDate();
      startDate =
        date.getDate() === 1
          ? setStartDateUnixTimestamp(
              newDate,
              date.getMonth() - 1,
              date.getFullYear()
            )
          : setStartDateUnixTimestamp(
              date.getDate() - 1,
              date.getMonth(),
              date.getFullYear()
            );
      endDate =
        date.getDate() === 1
          ? setDateUnixTimestamp(
              newDate,
              date.getMonth() - 1,
              date.getFullYear()
            )
          : setDateUnixTimestamp(
              date.getDate() - 1,
              date.getMonth(),
              date.getFullYear()
            );
      return `${obj.field} >= ${startDate} && ${obj.field} <= ${endDate}`;
    }
    case filterTypesOPTIONSConstant.CURRENT_WEEK: {
      // current week
      const monday = new Date(); // week start from Monday
      monday.setDate(monday.getDate() - monday.getDay() + 1);
      const sunday = new Date(); // week end with Sunday
      sunday.setDate(sunday.getDate() - sunday.getDay() + 7);

      startDate = setStartDateUnixTimestamp(
        monday.getDate(),
        monday.getMonth(),
        monday.getFullYear()
      );
      endDate = setEndDateUnixTimestamp(
        sunday.getDate(),
        sunday.getMonth(),
        sunday.getFullYear()
      );
      return `${obj.field} >= ${startDate} && ${obj.field} <= ${endDate}`;
    }
    case filterTypesOPTIONSConstant.PREVIOUS_WEEK: {
      // previous week
      const monday = new Date(); // week start from Monday
      monday.setDate(monday.getDate() - monday.getDay() - 6);
      const sunday = new Date(); // week end with Sunday
      sunday.setDate(sunday.getDate() - sunday.getDay());

      startDate = setStartDateUnixTimestamp(
        monday.getDate(),
        monday.getMonth(),
        monday.getFullYear()
      );
      endDate = setEndDateUnixTimestamp(
        sunday.getDate(),
        sunday.getMonth(),
        sunday.getFullYear()
      );
      return `${obj.field} >= ${startDate} && ${obj.field} <= ${endDate}`;
    }
    case filterTypesOPTIONSConstant.CURRENT_MONTH: {
      // current month
      startDate = setStartDateUnixTimestamp(
        1,
        date.getMonth(),
        date.getFullYear()
      );
      let newDate = new Date(
        date.getFullYear(),
        date.getMonth() + 1,
        0
      ).getDate();
      endDate = setEndDateUnixTimestamp(
        newDate,
        date.getMonth(),
        date.getFullYear()
      );
      return `${obj.field} >= ${startDate} && ${obj.field} <= ${endDate}`;
    }
    case filterTypesOPTIONSConstant.PREVIOUS_MONTH: {
      // previous month
      startDate = setStartDateUnixTimestamp(
        1,
        date.getMonth() - 1,
        date.getFullYear()
      );
      endDate = setEndDateUnixTimestamp(
        0,
        date.getMonth() - 1,
        date.getFullYear()
      );
      return `${obj.field} >= ${startDate} && ${obj.field} <= ${endDate}`;
    }
    case filterTypesOPTIONSConstant.CURRENT_YEAR: {
      // current year
      startDate = setStartDateUnixTimestamp(1, 0, date.getFullYear());
      endDate = setEndDateUnixTimestamp(0, 11, date.getFullYear());
      return `${obj.field} >= ${startDate} && ${obj.field} <= ${endDate}`;
    }
    case filterTypesOPTIONSConstant.PREVIOUS_YEAR: {
      // previous year
      startDate = setStartDateUnixTimestamp(1, 0, date.getFullYear() - 1);
      endDate = setEndDateUnixTimestamp(0, 11, date.getFullYear() - 1);
      return `${obj.field} >= ${startDate} && ${obj.field} <= ${endDate}`;
    }
    default:
  }
};

const setStartDateUnixTimestamp = (day, month, year) => {
  let date = new Date();

  date.setFullYear(year);
  date.setMonth(month);
  date.setDate(day);
  date.setHours(0, 0, 0, 0);
  date = date.getTime() / 1000;
  return date;
};

const setEndDateUnixTimestamp = (day, month, year) => {
  let date = new Date();

  date.setDate(day);
  date.setMonth(month);
  date.setFullYear(year);
  date.setHours(23, 59, 59, 0);
  date = date.getTime() / 1000;

  return date;
};

const setDateUnixTimestamp = (day, month, year) => {
  let date = new Date();

  date.setFullYear(year);
  date.setMonth(month);
  date.setDate(day);
  date.setHours(23, 59, 59, 0);
  date = date.getTime() / 1000;

  return date;
};

// --------------------------
export var Base64 = {
  _keyStr: "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789+/=",

  encode: function (input) {
    var output = "";
    var chr1, chr2, chr3, enc1, enc2, enc3, enc4;
    var i = 0;

    input = Base64._utf8_encode(input);

    while (i < input.length) {
      chr1 = input.charCodeAt(i++);
      chr2 = input.charCodeAt(i++);
      chr3 = input.charCodeAt(i++);

      enc1 = chr1 >> 2;
      enc2 = ((chr1 & 3) << 4) | (chr2 >> 4);
      enc3 = ((chr2 & 15) << 2) | (chr3 >> 6);
      enc4 = chr3 & 63;

      if (isNaN(chr2)) {
        enc3 = enc4 = 64;
      } else if (isNaN(chr3)) {
        enc4 = 64;
      }

      output =
        output +
        this._keyStr.charAt(enc1) +
        this._keyStr.charAt(enc2) +
        this._keyStr.charAt(enc3) +
        this._keyStr.charAt(enc4);
    }

    return output;
  },

  _utf8_encode: function (string) {
    string = string.replace(/\r\n/g, "\n");
    var utftext = "";

    for (var n = 0; n < string.length; n++) {
      var c = string.charCodeAt(n);

      if (c < 128) {
        utftext += String.fromCharCode(c);
      } else if (c > 127 && c < 2048) {
        utftext += String.fromCharCode((c >> 6) | 192);
        utftext += String.fromCharCode((c & 63) | 128);
      } else {
        utftext += String.fromCharCode((c >> 12) | 224);
        utftext += String.fromCharCode(((c >> 6) & 63) | 128);
        utftext += String.fromCharCode((c & 63) | 128);
      }
    }

    return utftext;
  },
};
