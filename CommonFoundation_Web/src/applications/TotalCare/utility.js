import { filterTypesOPTIONSConstant } from "./Constants";
import { UTCToStandardDateFormat } from "../../shared";

export const SLADateUtility = (value, state, setState) => {
  let date = new Date();
  let startDate;
  let endDate;

  const setStateHandler = (fDate, tDate) => {
    setState({
      ...state,
      fromDate: UTCToStandardDateFormat(fDate),
      toDate: UTCToStandardDateFormat(tDate),
    });
  };

  switch (value) {
    case filterTypesOPTIONSConstant.YESTERDAY: {
      // yesterday
      let newDate = new Date(date.getFullYear(), date.getMonth(), 0).getDate();

      startDate =
        date.getDate() === 1
          ? setUnixTimestamp(newDate, date.getMonth() - 1, date.getFullYear())
          : setUnixTimestamp(
              date.getDate() - 1,
              date.getMonth(),
              date.getFullYear()
            );
      endDate =
        date.getDate() === 1
          ? setUnixTimestamp(newDate, date.getMonth() - 1, date.getFullYear())
          : setUnixTimestamp(
              date.getDate() - 1,
              date.getMonth(),
              date.getFullYear()
            );
      return setStateHandler(startDate, endDate);
    }
    case filterTypesOPTIONSConstant.CURRENT_WEEK: {
      // current week
      const monday = new Date(); // week start from Monday
      monday.setDate(monday.getDate() - monday.getDay() + 1);

      startDate = setUnixTimestamp(
        monday.getDate(),
        monday.getMonth(),
        monday.getFullYear()
      );
      endDate =
        date.getDate() === 1
          ? setUnixTimestamp(
              date.getDate(),
              date.getMonth(),
              date.getFullYear()
            )
          : setUnixTimestamp(
              date.getDate() - 1,
              date.getMonth(),
              date.getFullYear()
            );
      return setStateHandler(startDate, endDate);
    }
    case filterTypesOPTIONSConstant.PREVIOUS_WEEK: {
      // previous week
      const monday = new Date(); // week start from Monday
      monday.setDate(monday.getDate() - monday.getDay() - 6);
      const sunday = new Date(); // week end with Sunday
      sunday.setDate(sunday.getDate() - sunday.getDay());

      startDate = setUnixTimestamp(
        monday.getDate(),
        monday.getMonth(),
        monday.getFullYear()
      );
      endDate = setUnixTimestamp(
        sunday.getDate(),
        sunday.getMonth(),
        sunday.getFullYear()
      );
      return setStateHandler(startDate, endDate);
    }
    case filterTypesOPTIONSConstant.CURRENT_MONTH: {
      // current month
      startDate = setUnixTimestamp(1, date.getMonth(), date.getFullYear());
      endDate =
        date.getDate() === 1
          ? setUnixTimestamp(
              date.getDate(),
              date.getMonth(),
              date.getFullYear()
            )
          : setUnixTimestamp(
              date.getDate() - 1,
              date.getMonth(),
              date.getFullYear()
            );
      return setStateHandler(startDate, endDate);
    }
    case filterTypesOPTIONSConstant.PREVIOUS_MONTH: {
      // previous month
      startDate = setUnixTimestamp(1, date.getMonth() - 1, date.getFullYear());
      endDate = setUnixTimestamp(0, date.getMonth(), date.getFullYear());
      return setStateHandler(startDate, endDate);
    }
    case filterTypesOPTIONSConstant.CURRENT_YEAR: {
      // current year
      startDate = setUnixTimestamp(1, 0, date.getFullYear());
      endDate =
        date.getDate() === 1
          ? setUnixTimestamp(
              date.getDate(),
              date.getMonth(),
              date.getFullYear()
            )
          : setUnixTimestamp(
              date.getDate() - 1,
              date.getMonth(),
              date.getFullYear()
            );
      return setStateHandler(startDate, endDate);
    }
    case filterTypesOPTIONSConstant.PREVIOUS_YEAR: {
      // previous year
      startDate = setUnixTimestamp(1, 0, date.getFullYear() - 1);
      endDate = setUnixTimestamp(0, 12, date.getFullYear() - 1);
      return setStateHandler(startDate, endDate);
    }
    default:
  }
};
const setUnixTimestamp = (day, month, year) => {
  let date = new Date();

  date.setFullYear(year);
  date.setMonth(month);
  date.setDate(day);
  date.setHours(0, 0, 0, 0);
  date = date.getTime() / 1000;

  return date;
};
