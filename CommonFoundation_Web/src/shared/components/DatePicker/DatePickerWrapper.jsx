import React, { useState, useEffect } from "react";
import DatePicker from "react-datepicker";
import { useTranslation } from "react-i18next";
import "react-datepicker/dist/react-datepicker.css";
import { getItemFromStorage } from "../../../system";

const DatePickerWrapper = (props) => {
  //Used for translation of key words.
  const { t } = useTranslation("common");

  const [dateFormat, setDateFormat] = useState();
  const [locale, setLocale] = useState("");
  const [isValid, setIsValid] = useState(false);

  // listen to the change and import the locale that is now required.
  useEffect(() => {
    const language = getItemFromStorage("locale");
    const importLocaleFile = async () => {
      // This webpack option stops all of the date-fns files being imported and chunked.
      const localeToSet = await import(
        /* webpackMode: "lazy", webpackChunkName: "df-[index]", webpackExclude: /_lib/ */
        `date-fns/locale/${language}`
      );
      setLocale(localeToSet.default);
    };
    if (language !== "en") importLocaleFile();
    // eslint-disable-next-line
  }, []);

  useEffect(() => {
    let selectedDateFormat = getItemFromStorage("dateFormat");
    if (selectedDateFormat) setDateFormat(selectedDateFormat);
    // eslint-disable-next-line
  }, [getItemFromStorage("dateFormat")]);

  useEffect(() => {
    if (props.isRequired && props.selectedDate === null) setIsValid(true);
    else setIsValid(false);
  }, [props.isRequired, props.selectedDate]);

  return (
    <div className="react-datepicker-wrapper">
      <DatePicker
        dateFormat={dateFormat && dateFormat}
        selected={props.selectedDate}
        onBlur={() => {
          if (props.isRequired && props.selectedDate === null) setIsValid(true);
        }}
        // onBlur={() => props.isRequired && props.selectedDate ? setIsValid(false) : setIsValid(true) }
        onChange={(date) => props.setSelectedDate(date)}
        className={`disabled_field input-height${isValid ? ` danger` : ""}`}
        placeholderText={dateFormat && t(dateFormat.toLowerCase())}
        locale={locale}
        disabled={props.disabled}
        popperClassName="datepicker-popperClass"
        maxDate={props.maxDate ? props.maxDate : null}
        minDate={props.minDate ? props.minDate : null}
        showPopperArrow={false}
      />
    </div>
  );
};

export default DatePickerWrapper;
