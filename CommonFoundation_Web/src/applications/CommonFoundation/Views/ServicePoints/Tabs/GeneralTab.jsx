import React, { useState, useEffect } from "react";
import Select from "react-select";
import { connect } from "react-redux";
import { useTranslation } from "react-i18next";
import { Col, Container, Row, Button } from "reactstrap";
import LoadingIcon from "mdi-react/LoadingIcon";
import ChevronRightIcon from "mdi-react/ChevronRightIcon";
import { AvForm, AvField } from "availity-reactstrap-validation";
import { servicePointsConstants } from "../../../Constants";
import {
  allSharedComponents,
  dateFormatToUTC,
  addInvalidationProperty,
  removeValidationProperty,
} from "../../../../../shared";
import { SCREEN_ELEMENT_TYPES, GENERIC_CRUD } from "../../../../../system";
import { servicePointsActions } from "../../../Redux/Actions";
import { CustomStyle } from "../../../../../shared/components/Multi-Select-Custom-Style/CustomStyle";
import ActivationHistory from "./ActivationHistory";

const { COMPONENT_NAME } = servicePointsConstants;
const { CREATE, UPDATE } = GENERIC_CRUD;

//You can extract any shared component needed from here.
const { FormInputWrapper, CustomCheckbox, Protect, DatePickerWrapper } =
  allSharedComponents;

const GeneralTab = (props) => {
  const { t } = useTranslation("common");

  const spinner = React.useCallback(
    (type) =>
      props.spinnerActions.findIndex((f) => f === COMPONENT_NAME + type),
    [props.spinnerActions]
  );

  const [selectedInactivationsReason, setSelectedInactivationsReason] =
    useState(null);
  const [selectedHolidayProfile, setSelectedHolidayProfile] = useState(null);
  const [selectedWorkingSchedule, setSelectedWorkingSchedule] = useState(null);
  const [selectedLocation, setSelectedLocation] = useState(null);
  const [selectedInactivationDate, setSelectedInactivationDate] =
    useState(null);
  const [isActivated, setIsActivated] = useState(true);
  const [isRequired, setIsRequired] = useState(!isActivated);

  const handleSubmit = (event, values) => {
    // Bulk update case
    if (props.isMultiEditEnabled) {
      let selectedRowsIds = [];
      props.selectedRows.forEach((row) => {
        selectedRowsIds = [...selectedRowsIds, row.id];
      });
      let dataToSend = {
        holidayProfileId: selectedHolidayProfile
          ? selectedHolidayProfile.id
          : null,
        workingScheduleId: selectedWorkingSchedule
          ? selectedWorkingSchedule.id
          : null,
        servicePointsIds: selectedRowsIds,
        IsActivated: isActivated,
      };
      props.multipleUpdateItem(dataToSend, props.gridState);
    } else {
      //
      if (
        selectedLocation === null ||
        selectedHolidayProfile === null ||
        selectedWorkingSchedule === null ||
        (selectedInactivationDate === null && !isActivated) ||
        (selectedInactivationDate !== null &&
          (selectedInactivationsReason === null ||
            selectedInactivationsReason.id === 0) &&
          !isActivated)
      ) {
        return;
      }
      const UTCSInactivationDate =
        selectedInactivationDate !== null
          ? dateFormatToUTC(selectedInactivationDate)
          : null;

      let dataToSend = {
        ...values,
        location: selectedLocation,
        holidayProfile: selectedHolidayProfile,
        workingSchedule: selectedWorkingSchedule,
        inactivationDate: !isActivated ? UTCSInactivationDate : null,
        inactivationReason:
          selectedInactivationsReason !== null && !isActivated
            ? selectedInactivationsReason
            : null,
        isActivated: isActivated,
      };
      props.setFormState({ ...props.formState, ...dataToSend });
      props.nextTab();
    }
  };

  useEffect(() => {
    if (
      selectedLocation !== null &&
      selectedLocation !== props.model.location
    ) {
      setSelectedHolidayProfile(selectedLocation.holidayProfile);
      setSelectedWorkingSchedule(selectedLocation.workingSchedule);
    }
    //eslint-disable-next-line
  }, [selectedLocation]);

  useEffect(() => {
    setSelectedInactivationsReason(props.formState.inactivationReason);
    setSelectedHolidayProfile(props.formState.holidayProfile);
    setSelectedWorkingSchedule(props.formState.workingSchedule);
    setSelectedLocation(props.formState.location);
    setSelectedInactivationDate(
      props.formState.inactivationDate
        ? new Date(props.formState.inactivationDate * 1000)
        : null
    );
    setIsActivated(props.formState.isActivated);
  }, [props.model, props.formState]);

  return (
    <Container>
      <Row>
        <Col>
          <AvForm
            id="servicePointsForm"
            className="form"
            onValidSubmit={handleSubmit}
          >
            <div className="tab__height tabs_scrollable">
              <div className="row m-0">
                {props.isMultiEditEnabled ? (
                  ""
                ) : (
                  <>
                    <FormInputWrapper
                      isRequired
                      label="service_points_name"
                      itemType={SCREEN_ELEMENT_TYPES.FIELD}
                      itemName="field_name"
                    >
                      <AvField
                        required
                        type="text"
                        maxLength="50"
                        name="name"
                        className="input-height"
                        value={props.formState.name}
                        disabled={props.model.disabled}
                        errorMessage={t("configurational_data_field")}
                        validate={{
                          required: { value: true },
                          pattern: {
                            value: /^[^!@#$%^&*()_+\-=[\]{};':"\\|,.<>/?`~]+$/,
                          },
                        }}
                      />
                    </FormInputWrapper>
                    <FormInputWrapper
                      isRequired
                      label="service_points_code"
                      itemType={SCREEN_ELEMENT_TYPES.FIELD}
                      itemName="field_code"
                    >
                      <AvField
                        required
                        type="text"
                        maxLength="50"
                        name="code"
                        className="input-height"
                        value={props.formState.code}
                        disabled={props.model.disabled}
                      />
                    </FormInputWrapper>
                    <FormInputWrapper
                      isRequired
                      label="service_points_ip_address"
                      itemType={SCREEN_ELEMENT_TYPES.FIELD}
                      itemName="field_ipAddress"
                    >
                      <AvField
                        required
                        type="text"
                        maxLength="50"
                        name="ipAddress"
                        className="input-height"
                        value={props.formState.ipAddress}
                        disabled={props.model.disabled}
                      />
                    </FormInputWrapper>

                    <FormInputWrapper
                      isRequired
                      label="service_points_computer_name"
                      itemType={SCREEN_ELEMENT_TYPES.FIELD}
                      itemName="field_computerName"
                    >
                      <AvField
                        required
                        type="text"
                        maxLength="50"
                        name="computerName"
                        className="input-height"
                        value={props.formState.computerName}
                        disabled={props.model.disabled}
                      />
                    </FormInputWrapper>
                    <div className=" col-md-12 col-sm-12 col-12">
                      <div className="form__form-group">
                        <span className="form__form-group-label">
                          {t("locations")}
                        </span>
                        <span className="required-class"> *</span>
                        <div className="form__form-group-field">
                          <div className="form__form-group-input-wrap">
                            <Protect
                              itemType={SCREEN_ELEMENT_TYPES.FIELD}
                              itemName="field_locationId"
                            >
                              <Select
                                styles={CustomStyle}
                                name="locationId"
                                options={props.allLocation}
                                value={selectedLocation}
                                onChange={setSelectedLocation}
                                maxMenuHeight={200}
                                getOptionLabel={(x) => x.name}
                                getOptionValue={(x) => x.id}
                                className="z-index3"
                                classNamePrefix=""
                                isDisabled={props.model.disabled}
                                onBlur={() =>
                                  addInvalidationProperty(
                                    selectedLocation ? selectedLocation : [],
                                    0
                                  )
                                }
                                onMenuOpen={() =>
                                  removeValidationProperty(
                                    selectedLocation ? selectedLocation : [],
                                    0
                                  )
                                }
                              />
                            </Protect>
                          </div>
                        </div>
                      </div>
                    </div>
                  </>
                )}
                <FormInputWrapper
                  isRequired={!props.isMultiEditEnabled}
                  label="working_schedules"
                  itemType={SCREEN_ELEMENT_TYPES.FIELD}
                  itemName="field_workingScheduleId"
                >
                  <Select
                    styles={CustomStyle}
                    name="workingScheduleId"
                    options={props.allWorkingSchedules}
                    value={selectedWorkingSchedule}
                    onChange={setSelectedWorkingSchedule}
                    maxMenuHeight={200}
                    getOptionLabel={(x) => x.name}
                    getOptionValue={(x) => x.id}
                    className="z-index2"
                    classNamePrefix=""
                    isDisabled={props.model.disabled}
                    onBlur={() =>
                      !props.isMultiEditEnabled
                        ? addInvalidationProperty(
                            selectedWorkingSchedule
                              ? selectedWorkingSchedule
                              : [],
                            props.isMultiEditEnabled ? 0 : 1
                          )
                        : ""
                    }
                    onMenuOpen={() =>
                      !props.isMultiEditEnabled
                        ? removeValidationProperty(
                            selectedWorkingSchedule
                              ? selectedWorkingSchedule
                              : [],
                            0
                          )
                        : ""
                    }
                  />
                </FormInputWrapper>
                <FormInputWrapper
                  isRequired={!props.isMultiEditEnabled}
                  label="holiday_profiles"
                  itemType={SCREEN_ELEMENT_TYPES.FIELD}
                  itemName="field_holidayProfileId"
                >
                  <Select
                    styles={CustomStyle}
                    name="holidayProfileId"
                    options={props.allHolidayProfiles}
                    value={selectedHolidayProfile}
                    onChange={setSelectedHolidayProfile}
                    maxMenuHeight={200}
                    getOptionLabel={(x) => x.name}
                    getOptionValue={(x) => x.id}
                    className="z-index1"
                    classNamePrefix=""
                    isDisabled={props.model.disabled}
                    onBlur={() =>
                      !props.isMultiEditEnabled
                        ? addInvalidationProperty(
                            selectedHolidayProfile
                              ? selectedHolidayProfile
                              : [],
                            props.isMultiEditEnabled ? 1 : 2
                          )
                        : ""
                    }
                    onMenuOpen={() =>
                      !props.isMultiEditEnabled
                        ? removeValidationProperty(
                            selectedHolidayProfile
                              ? selectedHolidayProfile
                              : [],
                            0
                          )
                        : ""
                    }
                  />
                </FormInputWrapper>
                <div className="col-md-4 col-sm-4 col-12 d-flex align-items-center">
                  <label
                    className="toggle-btn customizer__toggle ml-3 mb-2"
                    htmlFor="sp_activated_toggle"
                  >
                    <input
                      className="toggle-btn__input"
                      type="checkbox"
                      name="sp_activated_toggle"
                      id="sp_activated_toggle"
                      checked={isActivated}
                      onChange={() => setIsActivated(!isActivated)}
                      disabled={props.model.disabled}
                    />
                    <span className="toggle-btn__input-label switch__button" />
                    <span className="toggle__label mr-3 ml-3">
                      {isActivated ? t("active") : t("in_active")}
                    </span>
                  </label>
                </div>
                {props.isMultiEditEnabled ? (
                  ""
                ) : (
                  <>
                    <div className=" col-md-4 col-sm-4 col-12">
                      <div className="form__form-group">
                        <span className="form__form-group-label">
                          {t("service_points_inactivation_date")}
                        </span>
                        {!isActivated ? (
                          <span className="required-class"> *</span>
                        ) : (
                          ""
                        )}{" "}
                        <div className="form__form-group-field">
                          <div className="form__form-group-input-wrap">
                            <Protect
                              itemType={SCREEN_ELEMENT_TYPES.FIELD}
                              itemName="field_inactivationDate"
                            >
                              <DatePickerWrapper
                                selectedDate={selectedInactivationDate}
                                setSelectedDate={setSelectedInactivationDate}
                                disabled={props.model.disabled || isActivated}
                                isRequired={isRequired}
                              />
                            </Protect>
                          </div>
                        </div>
                      </div>
                    </div>
                    <div className=" col-md-4 col-sm-4 col-12">
                      <div className="form__form-group">
                        <span className="form__form-group-label">
                          {t("service_points_inactivation_reason")}
                        </span>
                        {!isActivated ? (
                          <span className="required-class"> *</span>
                        ) : (
                          ""
                        )}
                        <div className="form__form-group-field">
                          <div className="form__form-group-input-wrap">
                            <Protect
                              itemType={SCREEN_ELEMENT_TYPES.FIELD}
                              itemName="field_inactivationReasonId"
                            >
                              <Select
                                styles={CustomStyle}
                                name="inactivationReasonId"
                                options={props.allInactivationsReasons}
                                value={selectedInactivationsReason}
                                onChange={setSelectedInactivationsReason}
                                onBlur={() =>
                                  addInvalidationProperty(
                                    !isActivated &&
                                      selectedInactivationsReason &&
                                      selectedInactivationsReason.id !== 0
                                      ? selectedInactivationsReason
                                      : [],
                                    3
                                  )
                                }
                                onMenuOpen={() =>
                                  removeValidationProperty(
                                    !isActivated &&
                                      selectedInactivationsReason &&
                                      selectedInactivationsReason.id !== 0
                                      ? selectedInactivationsReason
                                      : [],
                                    0
                                  )
                                }
                                maxMenuHeight={200}
                                getOptionLabel={(x) => x.name}
                                getOptionValue={(x) => x.id}
                                className=""
                                classNamePrefix=""
                                isDisabled={props.model.disabled || isActivated}
                              />
                            </Protect>
                          </div>
                        </div>
                      </div>
                    </div>
                    {!props.model.isActive ? (
                      <FormInputWrapper
                        label="is_active"
                        itemName="field_isActive"
                        itemType={SCREEN_ELEMENT_TYPES.FIELD}
                      >
                        <CustomCheckbox
                          id="isActive"
                          name="isActive"
                          value={props.model.isActive}
                          disabled={props.model.disabled}
                          className="custom-control custom-checkbox z-index"
                        />
                      </FormInputWrapper>
                    ) : (
                      ""
                    )}
                  </>
                )}
              </div>
              {props.model.id ? <ActivationHistory /> : ""}
            </div>
          </AvForm>
          <hr />
          {props.isMultiEditEnabled ? (
            spinner(CREATE + UPDATE) > -1 ? (
              <div className="text-center mr-3 pull-right">
                <div className="spinner spinner__svg">
                  <LoadingIcon />
                </div>
              </div>
            ) : (
              <Button
                type="submit"
                color="success"
                form="servicePointsForm"
                className="btn btn-submit btn-success btn-sm pull-right"
                disabled={props.model.disabled}
              >
                {props.model.id ? t("update") : t("submit")}
              </Button>
            )
          ) : (
            <Button
              type="submit"
              color="success"
              form="servicePointsForm"
              className={`icon icon--right btn btn-next btn-success btn-sm ${
                props.rtl === "rtl" ? "pull-left" : "pull-right"
              } `}
              disabled={props.model.disabled}
              onClick={() => {
                !props.isMultiEditEnabled &&
                  addInvalidationProperty(
                    [],
                    !isActivated &&
                      (selectedInactivationsReason === null ||
                        selectedInactivationsReason.id === 0)
                      ? 3
                      : 2
                  );
                if (selectedInactivationDate === null && !isActivated)
                  setIsRequired(true);
              }}
            >
              <p>
                {t("next")} <ChevronRightIcon />
              </p>
            </Button>
          )}
        </Col>
      </Row>
    </Container>
  );
};

// Mapping the component's props to the reducer's state
const mapStateToProps = (state) => ({
  rtl: state.rtl.direction,
  selectedRows: state.system.selectedRows,
  formState: state.servicePoints.formState,
  spinnerActions: state.system.spinnerActions,
});

// Mapping the component's props to the related actions
const mapDispatchToProps = (dispatch) => ({
  setFormState: (data) => dispatch(servicePointsActions.setFormState(data)),
  multipleUpdateItem: (data, gridState) =>
    dispatch(servicePointsActions.multipleUpdateItem(data, gridState)),
});

// mapping actions via props
export default connect(mapStateToProps, mapDispatchToProps)(GeneralTab);
