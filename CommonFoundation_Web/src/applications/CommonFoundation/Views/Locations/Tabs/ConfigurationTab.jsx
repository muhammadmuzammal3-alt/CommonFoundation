import React, { useState, useEffect } from "react";
import Select from "react-select";
import { connect } from "react-redux";
import { useTranslation } from "react-i18next";
import ChevronLeftIcon from "mdi-react/ChevronLeftIcon";
import ChevronRightIcon from "mdi-react/ChevronRightIcon";
import { Button, Col, Container, Row } from "reactstrap";
import {
  allSharedComponents,
  addInvalidationProperty,
  removeValidationProperty,
} from "../../../../../shared";
import { SCREEN_ELEMENT_TYPES } from "../../../../../system";
import { locationActions } from "../../../Redux/Actions";
import { CustomStyle } from "../../../../../shared/components/Multi-Select-Custom-Style/CustomStyle";

//You can extract any shared component needed from here.
const { Protect } = allSharedComponents;

const Configuration = (props) => {
  const { t } = useTranslation("common");

  const [selectedOrganization, setSelectedOrganization] = useState(null);
  const [selectedHolidayProfile, setSelectedHolidayProfile] = useState(null);
  const [selectedWorkingSchedule, setSelectedWorkingSchedule] = useState(null);

  const handleSubmit = () => {
    if (
      selectedOrganization === null ||
      selectedHolidayProfile === null ||
      selectedWorkingSchedule === null
    ) {
      addInvalidationProperty([], 2);
      return;
    }
    props.setFormState({
      ...props.formState,
      organization: selectedOrganization,
      holidayProfile: selectedHolidayProfile,
      workingSchedule: selectedWorkingSchedule,
    });
    props.nextTab();
  };

  useEffect(() => {
    setSelectedOrganization(props.formState.organization);
    setSelectedHolidayProfile(props.formState.holidayProfile);
    setSelectedWorkingSchedule(props.formState.workingSchedule);
  }, [props.model, props.formState]);

  return (
    <Container>
      <Row>
        <Col>
          <div className="tab__height tabs__table tabs_scrollable">
            <div className="col-12">
              <div className="form__form-group">
                <span className="form__form-group-label">
                  {t("organizations")}
                </span>
                <span className="required-class"> *</span>
                <div className="form__form-group-field">
                  <div className="form__form-group-input-wrap">
                    <Protect
                      itemType={SCREEN_ELEMENT_TYPES.FIELD}
                      itemName="field_organizationId"
                    >
                      <Select
                        styles={CustomStyle}
                        name="organizationId"
                        options={props.allOrganizations}
                        value={selectedOrganization}
                        className="z-index3"
                        classNamePrefix=""
                        onChange={setSelectedOrganization}
                        maxMenuHeight={200}
                        getOptionLabel={(x) => x.name}
                        getOptionValue={(x) => x.id}
                        isDisabled={props.model.disabled}
                        onBlur={() =>
                          addInvalidationProperty(
                            selectedOrganization ? selectedOrganization : [],
                            0
                          )
                        }
                        onMenuOpen={() =>
                          removeValidationProperty(
                            selectedOrganization ? selectedOrganization : [],
                            0
                          )
                        }
                      />
                    </Protect>
                  </div>
                </div>
              </div>
            </div>
            <div className=" col-12">
              <div className="form__form-group">
                <span className="form__form-group-label">
                  {t("holiday_profiles")}
                </span>
                <span className="required-class"> *</span>
                <div className="form__form-group-field">
                  <div className="form__form-group-input-wrap">
                    <Protect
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
                        className="z-index2"
                        isDisabled={props.model.disabled}
                        classNamePrefix=""
                        onBlur={() =>
                          addInvalidationProperty(
                            selectedHolidayProfile
                              ? selectedHolidayProfile
                              : [],
                            1
                          )
                        }
                        onMenuOpen={() =>
                          removeValidationProperty(
                            selectedHolidayProfile
                              ? selectedHolidayProfile
                              : [],
                            0
                          )
                        }
                      />
                    </Protect>
                  </div>
                </div>
              </div>
            </div>
            <div className="col-12">
              <div className="form__form-group">
                <span className="form__form-group-label">
                  {t("working_schedules")}
                </span>
                <span className="required-class"> *</span>
                <div className="form__form-group-field">
                  <div className="form__form-group-input-wrap">
                    <Protect
                      itemType={SCREEN_ELEMENT_TYPES.FIELD}
                      itemName="field_workingSchdeuleId"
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
                        className="z-index1"
                        isDisabled={props.model.disabled}
                        classNamePrefix=""
                        onBlur={() =>
                          addInvalidationProperty(
                            selectedWorkingSchedule
                              ? selectedWorkingSchedule
                              : [],
                            2
                          )
                        }
                        onMenuOpen={() =>
                          removeValidationProperty(
                            selectedWorkingSchedule
                              ? selectedWorkingSchedule
                              : [],
                            0
                          )
                        }
                      />
                    </Protect>
                  </div>
                </div>
              </div>
            </div>
          </div>
          <hr />
          <div className="tabs_spinner">
            <Button
              type="button"
              color="success"
              className="icon btn btn-prev btn-success btn-sm pull-left"
              onClick={props.previousTab}
              disabled={props.model.disabled}
            >
              <p>
                <ChevronLeftIcon /> {t("previous")}
              </p>
            </Button>
            <Button
              type="button"
              color="success"
              className="icon icon--right btn btn-next btn-success btn-sm pull-right"
              onClick={handleSubmit}
              disabled={props.model.disabled}
            >
              <p>
                {t("next")} <ChevronRightIcon />
              </p>
            </Button>
          </div>
        </Col>
      </Row>
    </Container>
  );
};

// Mapping the component's props to the reducer's state
const mapStateToProps = (state) => ({
  formState: state.location.formState,
  allOrganizations: state.organization.allOrganizations,
  allHolidayProfiles: state.holidayProfiles.allHolidayProfiles,
  allWorkingSchedules: state.workingSchedules.allWorkingSchedules,
});

// Mapping the component's props to the related actions
const mapDispatchToProps = (dispatch) => ({
  setFormState: (data) => dispatch(locationActions.setFormState(data)),
});

// mapping actions via props
export default connect(mapStateToProps, mapDispatchToProps)(Configuration);
