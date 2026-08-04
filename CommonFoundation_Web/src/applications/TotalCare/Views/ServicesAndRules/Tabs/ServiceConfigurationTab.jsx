import React, { useEffect, useState } from "react";
import Select from "react-select";
import { connect } from "react-redux";
import { useTranslation } from "react-i18next";
import { Row, Container, Col, Button } from "reactstrap";
import ChevronRightIcon from "mdi-react/ChevronRightIcon";
import { AvForm, AvField } from "availity-reactstrap-validation";
import {
  allSharedComponents,
  addInvalidationProperty,
  removeValidationProperty,
} from "../../../../../shared";
import { SCREEN_ELEMENT_TYPES } from "../../../../../system";
import { servicesAndRulesActions } from "../../../Redux/Actions";
import { CustomStyle } from "../../../../../shared/components/Multi-Select-Custom-Style/CustomStyle";

//You can extract any shared component needed from here.
const { FormInputWrapper, CustomCheckbox } = allSharedComponents;

const ServiceConfigurationTab = (props) => {
  const { t } = useTranslation("common");

  const [value, setValue] = useState(false);
  const [selectedWorkingSchedule, setSelectedWorkingSchedule] = useState(null);

  const handleSubmit = (event, values) => {
    if (selectedWorkingSchedule === null) {
      return;
    }
    const object = {
      ...values,
      isCritical: value ? 1 : 0,
      workingSchedule: selectedWorkingSchedule,
    };
    props.setFormState({ ...props.formState, ...object });
    props.nextTab();
  };

  useEffect(() => {
    setValue(!!props.model.isCritical);
    setSelectedWorkingSchedule(props.model.workingSchedule);
  }, [props.model, props.formState]);

  return (
    <Container>
      <Row>
        <Col>
          <AvForm
            className="form"
            id="ServiceConfigurationForm"
            onValidSubmit={handleSubmit}
          >
            <div className="tab__height row m-0 tabs_scrollable">
              <FormInputWrapper
                isRequired
                label="service_short_description"
                itemType={SCREEN_ELEMENT_TYPES.FIELD}
                itemName="field_service_short_description"
              >
                <AvField
                  required
                  type="text"
                  name="serviceName"
                  maxLength="5000"
                  className="input-height"
                  value={props.formState.serviceName}
                  disabled={props.model.disabled}
                />
              </FormInputWrapper>
              <FormInputWrapper
                isRequired
                label="working_schedules"
                itemType={SCREEN_ELEMENT_TYPES.FIELD}
                itemName="field_service_working_schedule"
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
                  className=""
                  classNamePrefix=""
                  isDisabled={props.model.disabled}
                  onBlur={() =>
                    addInvalidationProperty(
                      selectedWorkingSchedule ? selectedWorkingSchedule : [],
                      0
                    )
                  }
                  onMenuOpen={() =>
                    removeValidationProperty(
                      selectedWorkingSchedule ? selectedWorkingSchedule : [],
                      0
                    )
                  }
                />
              </FormInputWrapper>
              <FormInputWrapper
                isRequired
                label="service_detailed_description"
                itemType={SCREEN_ELEMENT_TYPES.FIELD}
                itemName="field_service_detailed_description"
              >
                <AvField
                  required
                  type="textarea"
                  name="description"
                  maxLength="500"
                  value={props.formState.description}
                  disabled={props.model.disabled}
                />
              </FormInputWrapper>
              <div className="display-none col-md-6 col-sm-6 col-12"></div>

              <div className="col-md-6 col-sm-6 col-12">
                <label className="toggle-btn ml-0" htmlFor="critical_toggle">
                  <span className="toggle__label mr-0">
                    {t("service_critical_service")}
                  </span>
                  <input
                    className="toggle-btn__input"
                    type="checkbox"
                    name="critical_toggle"
                    id="critical_toggle"
                    checked={value}
                    onChange={() => setValue(!value)}
                    disabled={props.model.disabled}
                  />
                  <span className="toggle-btn__input-label ml-3 mr-3" />
                </label>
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
            </div>
          </AvForm>
          <hr />
          <Button
            type="submit"
            color="success"
            form="ServiceConfigurationForm"
            className={`icon icon--right btn btn-next btn-success btn-sm ${
              props.rtl === "rtl" ? "pull-left" : "pull-right"
            } `}
            disabled={props.model.disabled}
            onClick={() => addInvalidationProperty([], 0)}
          >
            <p>
              {t("next")} <ChevronRightIcon />
            </p>
          </Button>
        </Col>
      </Row>
    </Container>
  );
};

// Mapping the component's props to the reducer's state
const mapStateToProps = (state) => ({
  rtl: state.rtl.direction,
  formState: state.servicesAndRules.formState,
  allWorkingSchedules: state.servicesAndRules.allWorkingSchedules,
});

// Mapping the component's props to the related actions
const mapDispatchToProps = (dispatch) => ({
  setFormState: (data) => dispatch(servicesAndRulesActions.setFormState(data)),
});

// mapping actions via props
export default connect(
  mapStateToProps,
  mapDispatchToProps
)(ServiceConfigurationTab);
