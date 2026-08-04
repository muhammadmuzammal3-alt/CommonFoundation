import React, { useEffect, useState } from "react";
import { connect } from "react-redux";
import { useTranslation } from "react-i18next";
import { useLocation } from "react-router-dom";
import { Button, ButtonGroup, Card, Label } from "reactstrap";
import { AvForm, AvField } from "availity-reactstrap-validation";
import { filterTypesOPTIONSConstant, filterConstants } from "../../Constants";
import {
  clearProperty,
  dateFormatToUTC,
  UTCToDateFormat,
  allSharedComponents,
  addInvalidationProperty,
} from "../../../../shared";
import { SLADateUtility } from "../../utility";
import { systemActions, serviceAvailabilityActions } from "../../Redux/Actions";

//You can extract any shared component needed from here.
const { MultiSelectWithSelectAll, DatePickerWrapper } = allSharedComponents;

const currentDate = new Date(new Date().setDate(new Date().getDate() - 1));

const ServiceAvailabilityFilter = (props) => {
  const { t } = useTranslation("common");
  const location = useLocation();

  const [isRange, setIsRange] = useState(true);
  const [disabled, setDisabled] = useState(true);
  const [defaultParameterValues, setDefaultParameterValues] = useState({});
  const [selectedOrganization, setSelectedOrganization] = useState([]);
  const [selectedServicePoint, setSelectedServicePoint] = useState([]);
  const [selectedServiceGroup, setSelectedServiceGroup] = useState([]);
  const [selectedServices, setSelectedServices] = useState([]);
  const [selectedOption, setSelectedOption] = useState(
    filterConstants.service_points
  );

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

    let serviceMessage = "";
    let OragnizationMessage = "";
    let servicePointMessage = "";
    let serviceGroupMessage = "";

    if (selectedOrganization.length === props.allOrganizations.length) {
      OragnizationMessage = t("all");
    } else {
      // eslint-disable-next-line
      values.organizations.map((item) => {
        OragnizationMessage = `${OragnizationMessage} ${item},`;
      });
    }

    if (selectedServicePoint.length === props.allServicePoints.length) {
      servicePointMessage = t("all");
    } else {
      // eslint-disable-next-line
      values.servicePoints.map((item) => {
        servicePointMessage = `${servicePointMessage} ${item},`;
      });
    }

    if (selectedServiceGroup.length === props.allServiceGroups.length) {
      serviceGroupMessage = t("all");
    } else {
      // eslint-disable-next-line
      values.serviceGroups.map((item) => {
        serviceGroupMessage = `${serviceGroupMessage} ${item},`;
      });
    }

    if (selectedServices.length === props.allServices.length) {
      serviceMessage = t("all");
    } else {
      // eslint-disable-next-line
      values.service.map((item) => {
        serviceMessage = `${serviceMessage} ${item},`;
      });
    }

    if (selectedOption === filterConstants.service_points) {
      message = `${OragnizationMessage} ${t(
        "organization"
      )} and  ${servicePointMessage} ${t("service_points")} from ${message}`;
    } else if (selectedOption === filterConstants.service_groups) {
      message = `${OragnizationMessage} ${t(
        "organization"
      )} and  ${serviceGroupMessage} ${t("service_groups")} from ${message}`;
    } else {
      message = `${OragnizationMessage} ${t(
        "organization"
      )} and  ${serviceMessage} ${t("services")} from ${message}`;
    }
    props.setFilterBanner(message);
  };

  const handleSubmit = (event, values) => {
    let dataToSend = {};
    let dataToSendFilterBanner = {};

    if (selectedfromDate === null || selectedToDate === null) {
      return;
    }
    if (
      selectedOrganization.length !== 0 &&
      (selectedServicePoint.length !== 0 ||
        selectedServiceGroup.length !== 0 ||
        selectedServices.length !== 0)
    ) {
      let date = new Date(selectedToDate);
      date.setHours(5, 0, 0);

      dataToSend = {
        organizationIds: selectedOrganization.map((item) => item.id),
        servicePointIds: selectedServicePoint.map((item) => item.id),
        servicePointGroupIds: selectedServiceGroup.map((item) => item.id),
        serviceIds: selectedServices.map((item) => item.id),
        date: values.date,
        fromDate: selectedfromDate.toISOString().slice(0, 10),
        toDate: date.toISOString().slice(0, 10),
      };
      dataToSendFilterBanner = {
        service: selectedServices.map((item) => item.name),
        organizations: selectedOrganization.map((item) => item.name),
        servicePoints: selectedServicePoint.map((item) => item.name),
        serviceGroups: selectedServiceGroup.map((item) => item.name),
        date: values.date,
        fromDate: selectedfromDate.toISOString().slice(0, 10),
        toDate: date.toISOString().slice(0, 10),
      };
      setIsRange(false);
      createFilterBanner({ ...dataToSendFilterBanner });

      props.toggleEverythingSelected(false);
      props.allRowsCheckBoxToggler(false);

      props.filter({ ...dataToSend });
    }
  };

  const clearSelection = () => {
    clearProperty();
    setSelectedOrganization([]);
    setSelectedServicePoint([]);
    setSelectedOption(filterConstants.service_points);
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
      props.filter(null);
      setSelectedServicePoint([]);
      setSelectedOrganization([]);
      setSelectedOption(filterConstants.service_points);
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
    if (filterConstants.DATE_RANGE === value) {
      setDisabled(false);
      return;
    } else {
      setDisabled(true);
    }
    SLADateUtility(value, defaultParameterValues, setDefaultParameterValues);
  };

  const handleFieldChange = (e) => {
    const { value } = e.target;

    if (value === filterConstants.service_points) {
      setSelectedOption(value);
    }
    if (value === filterConstants.service_groups) {
      setSelectedOption(value);
    }
    if (value === filterConstants.services) {
      setSelectedOption(value);
    }
    setSelectedServices([]);
    setSelectedServicePoint([]);
    setSelectedServiceGroup([]);
  };

  useEffect(() => {
    if (!disabled && isRange) {
      setSelectedToDate(null);
    }
    setIsRange(true);
    // eslint-disable-next-line
  }, [selectedfromDate]);

  useEffect(() => {
    if (props.serviceId) {
      let dataToSend = {
        fromDate: selectedfromDate.toISOString().slice(0, 10),
        toDate: selectedToDate.toISOString().slice(0, 10),
      };
      props.getServiceUptimePerDay({ ...dataToSend }, props.serviceId);
    }
    // eslint-disable-next-line
  }, [props.serviceId]);

  useEffect(() => {
    if (props.servicePointId) {
      let date = new Date(selectedToDate);
      date.setHours(5, 0, 0);

      let dataToSend = {
        fromDate: selectedfromDate.toISOString().slice(0, 10),
        toDate: date.toISOString().slice(0, 10),
      };
      props.getServicePointServiceUptimePerDay(
        { ...dataToSend },
        props.servicePointId
      );
    }
    // eslint-disable-next-line
  }, [props.servicePointId]);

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
                  <option value="" disabled>
                    {t("select")}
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
                  <option value={filterConstants.DATE_RANGE}>
                    {t(filterConstants.DATE_RANGE)}
                  </option>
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
                      maxDate={currentDate}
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
                      isRequired
                      disabled={disabled}
                      maxDate={currentDate}
                      minDate={selectedfromDate}
                    />
                  </div>
                </div>
              </div>
              <div className="col-md-4 col-sm-4 col-12">
                <Label>{t("service_points_or_sp_groups")}</Label>
                <span className="required-class"> *</span>
                <AvField
                  type="select"
                  name="service_points_or_sp_groups"
                  value={selectedOption}
                  required
                  className="react-select theme-light react-select__control input-height"
                  onChange={handleFieldChange}
                >
                  <option value={filterConstants.service_points}>
                    {t(filterConstants.service_points)}
                  </option>
                  <option value={filterConstants.service_groups}>
                    {t(filterConstants.service_groups)}
                  </option>
                  <option value={filterConstants.services}>
                    {t(filterConstants.services)}
                  </option>
                </AvField>
              </div>
              {selectedOption === filterConstants.service_points ? (
                <div className="col-md-4 col-sm-4 col-12 mb-3">
                  <Label>{t("service_points")}</Label>
                  <MultiSelectWithSelectAll
                    isRequired
                    options={props.allServicePoints}
                    value={selectedServicePoint}
                    onChange={setSelectedServicePoint}
                    index={0}
                    zIndexValue={1000000}
                  />
                </div>
              ) : selectedOption === filterConstants.service_groups ? (
                <div className="col-md-4 col-sm-4 col-12 mb-3">
                  <Label>{t("service_groups")}</Label>
                  <MultiSelectWithSelectAll
                    isRequired
                    options={props.allServiceGroups}
                    value={selectedServiceGroup}
                    onChange={setSelectedServiceGroup}
                    index={0}
                    zIndexValue={1000000}
                  />
                </div>
              ) : selectedOption === filterConstants.services ? (
                <div className="col-md-4 col-sm-4 col-12 mb-3">
                  <Label>{t("services")}</Label>
                  <MultiSelectWithSelectAll
                    isRequired
                    options={props.allServices}
                    value={selectedServices}
                    onChange={setSelectedServices}
                    index={0}
                    zIndexValue={1000000}
                  />
                </div>
              ) : (
                ""
              )}
              <div className="col-md-4 col-sm-4 col-12 mb-3">
                <Label>{t("organization")}</Label>
                <MultiSelectWithSelectAll
                  isRequired
                  options={props.allOrganizations}
                  value={selectedOrganization}
                  onChange={setSelectedOrganization}
                  index={1}
                  zIndexValue={1000001}
                />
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
                        clearSelection();
                        props.filter(null);
                        props.setFilterBanner("");
                        setDisabled(true);
                      }}
                    >
                      <i className="fa fa-window-close" /> {t("cancel")}
                    </Button>
                    <Button
                      type="submit"
                      color="success"
                      onClick={() => {
                        addInvalidationProperty(
                          selectedOption === filterConstants.service_points
                            ? selectedServicePoint
                            : selectedOption === filterConstants.service_groups
                            ? selectedServiceGroup
                            : selectedServices,
                          0
                        );
                        addInvalidationProperty(selectedOrganization, 1);
                      }}
                    >
                      <i className="fa  fa-filter" />
                      {t("apply_filter")}
                    </Button>
                  </ButtonGroup>
                ) : (
                  <ButtonGroup className="pull-right">
                    <Button
                      type="submit"
                      color="success"
                      onClick={() => {
                        addInvalidationProperty(
                          selectedOption === filterConstants.service_points
                            ? selectedServicePoint
                            : selectedOption === filterConstants.service_groups
                            ? selectedServiceGroup
                            : selectedServices,
                          0
                        );
                        addInvalidationProperty(selectedOrganization, 1);
                      }}
                    >
                      <i className="fa  fa-filter" />
                      {t("apply_filter")}
                    </Button>
                    <Button
                      type="button"
                      color="success"
                      onClick={() => {
                        clearSelection();
                        props.filter(null);
                        props.setFilterBanner("");
                        setDisabled(true);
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
  allServices: state.serviceAvailability.allServices,
  allOrganizations: state.serviceAvailability.allOrganizations,
  allServicePoints: state.serviceAvailability.allServicePoints,
  allServiceGroups: state.serviceAvailability.allServiceGroups,
  filterExpression: state.system.filterExpression,
  allRowsCheckBoxToggler: state.system.allRowsToggler,
});

const mapDispatchToProps = (dispatch) => ({
  setFilterBanner: (data) => dispatch(systemActions.setFilterBanner(data)),
  clearFilter: (data) => dispatch(systemActions.clearFilterBanner(data)),
  toggleEverythingSelected: (flag) =>
    dispatch(systemActions.toggleEverythingSelected(flag)),

  getServiceUptimePerDay: (data, id) =>
    dispatch(serviceAvailabilityActions.getServiceUptimePerDay(data, id)),
  getServicePointServiceUptimePerDay: (data, id) =>
    dispatch(
      serviceAvailabilityActions.getServicePointServiceUptimePerDay(data, id)
    ),
});

// mapping action and store the function via props
export default connect(
  mapStateToProps,
  mapDispatchToProps
)(ServiceAvailabilityFilter);
