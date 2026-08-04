import React, { useEffect, useState } from "react";
import { connect } from "react-redux";
import { useLocation } from "react-router-dom";
import { useTranslation } from "react-i18next";
import { preDefineDateCalculation } from "../../utility";
import { Button, ButtonGroup, Card, Label } from "reactstrap";
import { AvForm, AvField } from "availity-reactstrap-validation";
import {
  filterTypesOPTIONSConstant,
  suspectTransactionsFilterConstants,
} from "../../Constants";
import {
  dateFormatToUTC,
  UTCToDateFormat,
  allSharedComponents,
} from "../../../../shared";
import { systemActions, suspectTransactionActions } from "../../Redux/Actions";

//You can extract any shared component needed from here.
const { DatePickerWrapper } = allSharedComponents;

const { SUSPECT, MANUALLY_CLOSED, DATE_AFTER, DATE_RANGE } =
  suspectTransactionsFilterConstants;

const SuspectTransactionFilter = (props) => {
  const { t } = useTranslation("common");
  const location = useLocation();

  const [disabled, setDisabled] = useState(true);
  const [toDateDisabled, setToDateDisabled] = useState(false);
  const [defaultParameterValues, setDefaultParameterValues] = useState({});
  const [selectedfromDate, setSelectedFromDate] = useState(
    new Date(props.defaultParameters.fromDate)
  );
  const [selectedToDate, setSelectedToDate] = useState(
    new Date(props.defaultParameters.toDate)
  );

  const convertIntoDDMMYYY = (value) => {
    if (value) {
      let date = new Date(value);
      date = dateFormatToUTC(date);
      date = UTCToDateFormat(date);
      return date;
    }
  };

  const createFilterBanner = (values) => {
    let message = "";

    if (values.toDate === null) {
      message = `${convertIntoDDMMYYY(values.fromDate)}`;
    } else {
      message = `${convertIntoDDMMYYY(
        values.fromDate
      )}  to  ${convertIntoDDMMYYY(values.toDate)}`;
    }

    if (Number(values.status) === SUSPECT) {
      props.isFilterActionsDisable(false);
      message = `${t("suspect")} Transactions from  ${message}`;
    } else {
      props.isFilterActionsDisable(true);
      message = `${t("manually_closed")} Transactions from  ${message}`;
    }

    props.setFilterBanner(message);
  };

  const handleSubmit = (event, values) => {
    if (
      selectedfromDate === null ||
      (selectedToDate === null && !toDateDisabled)
    ) {
      return;
    }
    let dataToSend = {
      date: values.date,
      fromDate: selectedfromDate.toISOString().slice(0, 10),
      toDate: toDateDisabled ? null : selectedToDate.toISOString().slice(0, 10),
      status: values.status,
    };

    createFilterBanner({ ...dataToSend });
    clearSelection();
    props.filter({ ...dataToSend });
  };

  const clearSelection = () => {
    props.toggleEverythingSelected(false);
    props.allRowsCheckBoxToggler(false);
    setDefaultParameterValues({ ...props.defaultParameters });
  };

  useEffect(() => {
    setDefaultParameterValues({ ...props.defaultParameters });
  }, [props.defaultParameters]);

  useEffect(() => {
    props.setFilterBanner("");
    //eslint-disable-next-line
  }, [location]);

  useEffect(() => {
    if (props.filterExpression === "") {
      setDisabled(true);
      setToDateDisabled(false);
      props.filter(null);
      props.isFilterActionsDisable(false);
    }
    // eslint-disable-next-line
  }, [props.filterExpression]);

  useEffect(() => {
    if (defaultParameterValues) {
      setSelectedFromDate(
        defaultParameterValues.fromDate
          ? new Date(defaultParameterValues.fromDate)
          : null
      );
      setSelectedToDate(
        defaultParameterValues.toDate
          ? new Date(defaultParameterValues.toDate)
          : null
      );
    }
  }, [defaultParameterValues]);

  const valueChangeHandler = (e) => {
    const { value } = e.target;
    if ("DATE_RANGE" === value) {
      setDisabled(false);
      setToDateDisabled(false);
      return;
    } else if ("DATE_AFTER" === value) {
      setDefaultParameterValues({ ...defaultParameterValues, toDate: "" });
      setToDateDisabled(true);
      setDisabled(false);
      return;
    } else {
      setDisabled(true);
      setToDateDisabled(false);
    }
    preDefineDateCalculation(
      value,
      defaultParameterValues,
      setDefaultParameterValues
    );
  };

  return (
    <React.Fragment>
      <div className="role-card m-2">
        <Card body outline color="secondary" className="filter-boxShadow">
          <AvForm className="form" onValidSubmit={handleSubmit}>
            <div className="row m-0">
              <div className="col-md-4 col-sm-4 col-12">
                <Label>{t("date")}</Label>
                <span className="required-class"> *</span>
                <AvField
                  type="select"
                  name="date"
                  value={defaultParameterValues.date}
                  required
                  className="react-select theme-light react-select__control input-height"
                  onChange={valueChangeHandler}
                >
                  <option value={filterTypesOPTIONSConstant.TODAY}>
                    {t(filterTypesOPTIONSConstant.TODAY)}
                  </option>
                  <option value={filterTypesOPTIONSConstant.YESTERDAY}>
                    {t(filterTypesOPTIONSConstant.YESTERDAY)}
                  </option>
                  <option value={filterTypesOPTIONSConstant.CURRENT_WEEK}>
                    {t(filterTypesOPTIONSConstant.CURRENT_WEEK)}
                  </option>
                  <option value={filterTypesOPTIONSConstant.PREVIOUS_WEEK}>
                    {t(filterTypesOPTIONSConstant.PREVIOUS_WEEK)}
                  </option>
                  <option value={filterTypesOPTIONSConstant.CURRENT_MONTH}>
                    {t(filterTypesOPTIONSConstant.CURRENT_MONTH)}
                  </option>
                  <option value={filterTypesOPTIONSConstant.PREVIOUS_MONTH}>
                    {t(filterTypesOPTIONSConstant.PREVIOUS_MONTH)}
                  </option>
                  <option value={filterTypesOPTIONSConstant.CURRENT_YEAR}>
                    {t(filterTypesOPTIONSConstant.CURRENT_YEAR)}
                  </option>
                  <option value={filterTypesOPTIONSConstant.PREVIOUS_YEAR}>
                    {t(filterTypesOPTIONSConstant.PREVIOUS_YEAR)}
                  </option>
                  <option value={DATE_AFTER}>{t(DATE_AFTER)}</option>
                  <option value={DATE_RANGE}>{t(DATE_RANGE)}</option>
                </AvField>
              </div>
              <div className="col-md-4 col-sm-4 col-12">
                <Label>{t("from_date")}</Label>
                <span className="required-class"> *</span>
                <div className="form__form-group-field">
                  <div className="form__form-group-input-wrap">
                    <DatePickerWrapper
                      selectedDate={selectedfromDate}
                      setSelectedDate={setSelectedFromDate}
                      isRequired={true}
                      disabled={disabled}
                    />
                  </div>
                </div>
              </div>
              <div className="col-md-4 col-sm-4 col-12">
                <Label>{t("to_date")}</Label>
                <span className="required-class"> *</span>
                <div className="form__form-group-field">
                  <div className="form__form-group-input-wrap">
                    <DatePickerWrapper
                      selectedDate={selectedToDate}
                      setSelectedDate={setSelectedToDate}
                      isRequired={!toDateDisabled}
                      disabled={disabled || toDateDisabled}
                    />
                  </div>
                </div>
              </div>
              <div className="col-md-4 col-sm-4 col-12">
                <Label>{t("status")}</Label>
                <span className="required-class"> *</span>
                <AvField
                  type="select"
                  name="status"
                  value={defaultParameterValues.status}
                  required
                  className="react-select theme-light react-select__control input-height"
                >
                  <option value="" disabled>
                    {t("select")}
                  </option>
                  <option value={SUSPECT}>{t("suspect")}</option>
                  <option value={MANUALLY_CLOSED}>
                    {t("manually_closed")}
                  </option>
                </AvField>
              </div>
            </div>

            <div className="row m-0">
              <div className="col-4 col-md-2" />
              <div className="col-8 col-md-10 p-0">
                {props.rtl.direction === "rtl" ? (
                  <ButtonGroup className="pull-left" dir="ltr">
                    <Button
                      type="button"
                      color="success"
                      onClick={() => {
                        props.filter(null);
                        clearSelection();
                        props.setFilterBanner("");
                        setDisabled(true);
                        setToDateDisabled(false);
                      }}
                    >
                      <i className="fa fa-window-close" /> {t("cancel")}
                    </Button>
                    <Button type="submit" color="success">
                      <i className="fa  fa-filter" />
                      {t("apply_filter")}
                    </Button>
                  </ButtonGroup>
                ) : (
                  <ButtonGroup className="pull-right">
                    <Button type="submit" color="success">
                      <i className="fa  fa-filter" />
                      {t("apply_filter")}
                    </Button>
                    <Button
                      type="button"
                      color="success"
                      onClick={() => {
                        props.filter(null);
                        clearSelection();
                        props.setFilterBanner("");
                        setDisabled(true);
                        setToDateDisabled(false);
                      }}
                    >
                      <i className="fa fa-window-close" /> {t("cancel")}
                    </Button>
                  </ButtonGroup>
                )}
              </div>
            </div>
          </AvForm>
        </Card>
      </div>
    </React.Fragment>
  );
};

// Mapping the component's props to the reducer's state
const mapStateToProps = (state) => ({
  rtl: state.rtl,
  filterExpression: state.system.filterExpression,
  allRowsCheckBoxToggler: state.system.allRowsToggler,
});
const mapDispatchToProps = (dispatch) => ({
  setFilterBanner: (data) => dispatch(systemActions.setFilterBanner(data)),
  clearFilter: (data) => dispatch(systemActions.clearFilterBanner(data)),
  isFilterActionsDisable: (data) =>
    dispatch(suspectTransactionActions.isFilterActionsDisable(data)),
  toggleEverythingSelected: (flag) =>
    dispatch(systemActions.toggleEverythingSelected(flag)),
});

// mapping action and store the function via props
export default connect(
  mapStateToProps,
  mapDispatchToProps
)(SuspectTransactionFilter);
