import React, { useEffect, useState } from "react";
import { connect } from "react-redux";
import { useLocation } from "react-router-dom";
import { useTranslation } from "react-i18next";
import { Button, ButtonGroup, Card, Label } from "reactstrap";
import { AvForm, AvField } from "availity-reactstrap-validation";
import {
  filterTypesOPTIONSConstant,
  dailyTransactionsFilterConstants,
} from "../../Constants";
import {
  dateFormatToUTC,
  UTCToDateFormat,
  allSharedComponents,
  clearProperty,
} from "../../../../shared";
import { systemActions } from "../../Redux/Actions";
import { preDefineDateCalculation } from "../../utility";

//You can extract any shared component needed from here.
const { MultiSelectWithSelectAll, DatePickerWrapper } = allSharedComponents;

const { DATE_AFTER, DATE_RANGE } = dailyTransactionsFilterConstants;

const selectAll = {
  id: "-1", //default ID to show select all option in dropdown
  name: "Select All",
};
const allPaymentType = [
  { id: 1, name: "Cash" },
  { id: 2, name: "Card" },
];
const allTransactionType = [
  { id: 1, name: "Prepaid" },
  { id: 2, name: "Payment" },
];

const DailyTransactionFilter = (props) => {
  const { t } = useTranslation("common");
  const location = useLocation();

  const [disabled, setDisabled] = useState(true);
  const [toDateDisabled, setToDateDisabled] = useState(false);
  const [defaultParameterValues, setDefaultParameterValues] = useState({});
  const [selectedLocation, setSelectedLocation] = useState([selectAll]);
  const [selectedServicePoint, setSelectedServicePoint] = useState([selectAll]);
  const [selectedPaymentType, setSelectedPaymentType] = useState([selectAll]);
  const [selectedTransactionType, setSelectedTransactionType] = useState([
    selectAll,
  ]);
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

    let storeMessage = "";
    let pickupTerminalMessage = "";
    let paymentTypeMessage = "";
    let transactionTypeMessage = "";

    if (
      values.locationCodes[0] === selectAll.name ||
      selectedLocation.length === props.dailyTransactions.allLocations.length
    ) {
      storeMessage = t("all");
    } else {
      // eslint-disable-next-line
      values.locationCodes.map((item) => {
        storeMessage = `${storeMessage} ${item},`;
      });
    }

    if (
      values.servicePointCodes[0] === selectAll.name ||
      selectedServicePoint.length ===
        props.dailyTransactions.allServicePoints.length
    ) {
      pickupTerminalMessage = t("all");
    } else {
      // eslint-disable-next-line
      values.servicePointCodes.map((item) => {
        pickupTerminalMessage = `${pickupTerminalMessage} ${item},`;
      });
    }

    if (
      values.transactionType[0] === selectAll.name ||
      selectedTransactionType.length === allTransactionType.length
    ) {
      transactionTypeMessage = t("all");
    } else {
      // eslint-disable-next-line
      values.transactionType.map((item) => {
        transactionTypeMessage = `${transactionTypeMessage} ${item},`;
      });
    }

    if (
      values.paymentType[0] === selectAll.name ||
      selectedPaymentType.length === allPaymentType.length
    ) {
      paymentTypeMessage = t("all");
    } else {
      // eslint-disable-next-line
      values.paymentType.map((item) => {
        paymentTypeMessage = `${paymentTypeMessage} ${item},`;
      });
    }

    message = `${storeMessage} ${t("store")} and  ${pickupTerminalMessage} ${t(
      "pickup_terminal"
    )} and  ${transactionTypeMessage} ${t(
      "transaction_type"
    )} and  ${paymentTypeMessage} ${t("payment_type")} from ${message}`;

    props.setFilterBanner(message);
  };

  const handleSubmit = (event, values) => {
    let dataToSend = {};
    let dataToSendFilterBanner = {};
    if (
      selectedfromDate === null ||
      (selectedToDate === null && !toDateDisabled)
    ) {
      return;
    }
    if (
      selectedLocation.length !== 0 &&
      selectedServicePoint.length !== 0 &&
      selectedPaymentType.length !== 0 &&
      selectedTransactionType.length !== 0
    ) {
      dataToSend = {
        locationCodes: selectedLocation.map((item) =>
          item.id === selectAll.id ? item.id : item.name
        ),
        servicePointCodes: selectedServicePoint.map((item) =>
          item.id === selectAll.id ? item.id : item.name
        ),
        transactionType:
          selectedTransactionType[0].id === selectAll.id ||
          selectedTransactionType.length === allTransactionType.length
            ? selectAll.id
            : selectedTransactionType[0].name,
        paymentType:
          selectedPaymentType[0].id === selectAll.id ||
          selectedPaymentType.length === allPaymentType.length
            ? selectAll.id
            : selectedPaymentType[0].name,
        fromDate: selectedfromDate.toISOString().slice(0, 10),
        toDate: toDateDisabled
          ? null
          : selectedToDate.toISOString().slice(0, 10),
        date: values.date,
      };

      dataToSendFilterBanner = {
        locationCodes: selectedLocation.map((item) => item.name),
        servicePointCodes: selectedServicePoint.map((item) => item.name),
        transactionType: selectedTransactionType.map((item) => item.name),
        paymentType: selectedPaymentType.map((item) => item.name),
        fromDate: selectedfromDate.toISOString().slice(0, 10),
        toDate: toDateDisabled
          ? null
          : selectedToDate.toISOString().slice(0, 10),
      };

      createFilterBanner({ ...dataToSendFilterBanner });
      props.toggleEverythingSelected(false);
      props.allRowsCheckBoxToggler(false);
      props.filter({ ...dataToSend });
    }
  };

  const clearSelection = () => {
    clearProperty();
    setSelectedLocation([selectAll]);
    setSelectedPaymentType([selectAll]);
    setSelectedServicePoint([selectAll]);
    setSelectedTransactionType([selectAll]);
    props.allRowsCheckBoxToggler(false);
    props.toggleEverythingSelected(false);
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
      setSelectedLocation([selectAll]);
      setSelectedServicePoint([selectAll]);
      setSelectedPaymentType([selectAll]);
      setSelectedTransactionType([selectAll]);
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
              <div className="col-md-8 col-sm-8 col-12">
                <Label>{t("store")}</Label>
                <MultiSelectWithSelectAll
                  isRequired
                  options={props.dailyTransactions.allLocations}
                  value={selectedLocation}
                  onChange={setSelectedLocation}
                  index={0}
                  zIndexValue={1000000}
                />
              </div>
              <div className="col-md-4 col-sm-4 col-12">
                <Label>{t("transaction_type")}</Label>
                <MultiSelectWithSelectAll
                  isRequired
                  options={allTransactionType}
                  value={selectedTransactionType}
                  onChange={setSelectedTransactionType}
                  index={1}
                  zIndexValue={1000001}
                />
              </div>
              <div className="col-md-8 col-sm-8 col-12">
                <Label>{t("pickup_terminal")}</Label>
                <MultiSelectWithSelectAll
                  isRequired
                  options={props.dailyTransactions.allServicePoints}
                  value={selectedServicePoint}
                  onChange={setSelectedServicePoint}
                  index={2}
                  zIndexValue={1000002}
                />
              </div>
              <div className="col-md-4 col-sm-4 col-12">
                <Label>{t("payment_type")}</Label>
                <MultiSelectWithSelectAll
                  isRequired
                  options={allPaymentType}
                  value={selectedPaymentType}
                  onChange={setSelectedPaymentType}
                  index={3}
                  zIndexValue={1000004}
                />
              </div>
            </div>

            <div className="row m-0 mt-3">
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
  dailyTransactions: state.dailyTransactions,
  filterExpression: state.system.filterExpression,
  allRowsCheckBoxToggler: state.system.allRowsToggler,
});

const mapDispatchToProps = (dispatch) => ({
  setFilterBanner: (data) => dispatch(systemActions.setFilterBanner(data)),
  clearFilter: (data) => dispatch(systemActions.clearFilterBanner(data)),
  toggleEverythingSelected: (flag) =>
    dispatch(systemActions.toggleEverythingSelected(flag)),
});

// mapping action and store the function via props
export default connect(
  mapStateToProps,
  mapDispatchToProps
)(DailyTransactionFilter);
