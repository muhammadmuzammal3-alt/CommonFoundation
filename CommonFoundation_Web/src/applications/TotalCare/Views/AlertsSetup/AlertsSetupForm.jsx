import React, { useState, useEffect } from "react";
import Select from "react-select";
import { connect } from "react-redux";
import { useTranslation } from "react-i18next";
import { Col, Container, Row, Button } from "reactstrap";
import ChevronRightIcon from "mdi-react/ChevronRightIcon";
import { AvForm, AvField } from "availity-reactstrap-validation";
import {
  allSharedComponents,
  addInvalidationProperty,
  removeValidationProperty,
} from "../../../../shared";
import { SCREEN_ELEMENT_TYPES } from "../../../../system";
import { alertsSetupActions } from "../../Redux/Actions";
import { CustomStyle } from "../../../../shared/components/Multi-Select-Custom-Style/CustomStyle";

//You can extract any shared component needed from here.
const { FormInputWrapper, CustomCheckbox } = allSharedComponents;

const AlertsSetupForm = (props) => {
  const { t } = useTranslation("common");

  const [activeAlert, setActiveAlert] = useState(false);
  const [selectedOrganization, setSelectedOrganization] = useState([]);

  const handleSubmit = (event, values) => {
    if (
      selectedOrganization === null ||
      (selectedOrganization && selectedOrganization.length === 0)
    ) {
      return;
    }

    let dataToSend = {
      ...values,
      isAlertActive: activeAlert,
      organizations: selectedOrganization,
    };

    let object = {
      ids: selectedOrganization.map((org) => org.id),
    };

    props.setFormState({ ...props.formState, ...dataToSend });
    props.getAllTemplatesByOragnization(object);
    props.nextTab();
  };

  useEffect(() => {
    setActiveAlert(props.formState.isAlertActive);
    setSelectedOrganization(props.formState.organizations);
  }, [props.model, props.formState]);

  return (
    <Container>
      <Row>
        <Col className="padding-rl">
          {props.tab ? (
            <>
              <AvForm
                id="alertsSetupForm"
                className="form"
                onValidSubmit={handleSubmit}
              >
                <div className="tab__height row m-0 tabs_scrollable">
                  <FormInputWrapper
                    isRequired
                    label="alerts_setup_id"
                    itemType={SCREEN_ELEMENT_TYPES.FIELD}
                    itemName="field_alerts_setup_id"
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
                    label="organizations"
                    isRequired
                    itemType={SCREEN_ELEMENT_TYPES.FIELD}
                    itemName="field_organizaionId"
                  >
                    <Select
                      isMulti
                      styles={CustomStyle}
                      name="organizaionId"
                      options={props.allOrganizations}
                      value={selectedOrganization}
                      onChange={(e) => {
                        setSelectedOrganization(e);
                      }}
                      maxMenuHeight={200}
                      getOptionLabel={(x) => t(x.name)}
                      getOptionValue={(x) => x.id}
                      className="z-index1"
                      classNamePrefix=""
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
                  </FormInputWrapper>
                  <FormInputWrapper
                    isRequired
                    label="alerts_setup_description"
                    itemType={SCREEN_ELEMENT_TYPES.FIELD}
                    itemName="field_alerts_setup_description"
                  >
                    <AvField
                      required
                      type="text"
                      maxLength="50"
                      name="description"
                      className="input-height"
                      value={props.formState.description}
                      disabled={props.model.disabled}
                    />
                  </FormInputWrapper>
                  <FormInputWrapper label="">
                    <label
                      className="toggle-btn ml-0 pt-3 pb-3"
                      htmlFor="activeAlert_toggle"
                    >
                      <span className="toggle__label mr-0">
                        {t("alerts_setup_active_alert")}
                      </span>
                      <input
                        className="toggle-btn__input"
                        type="checkbox"
                        name="activeAlert_toggle"
                        id="activeAlert_toggle"
                        checked={activeAlert}
                        onChange={() => setActiveAlert(!activeAlert)}
                        disabled={props.model.disabled}
                      />
                      <span className="toggle-btn__input-label switch__button ml-3 mr-3" />
                    </label>
                  </FormInputWrapper>
                  {!props.model.isActive ? (
                    <FormInputWrapper
                      label="is_active"
                      itemType={SCREEN_ELEMENT_TYPES.FIELD}
                      itemName="field_isActive"
                    >
                      <CustomCheckbox
                        className="custom-control custom-checkbox z-index"
                        name="isActive"
                        id="isActive"
                        value={props.model.isActive}
                        disabled={props.model.disabled}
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
                form="alertsSetupForm"
                className={`icon icon--right btn btn-next btn-success btn-sm ${
                  props.rtl === "rtl" ? "pull-left" : "pull-right"
                } `}
                onClick={() => addInvalidationProperty(selectedOrganization, 0)}
                disabled={props.model.disabled}
              >
                <p>
                  {t("next")} <ChevronRightIcon />
                </p>
              </Button>
            </>
          ) : (
            ""
          )}
        </Col>
      </Row>
    </Container>
  );
};

// Mapping the component's props to the reducer's state
const mapStateToProps = (state) => ({
  rtl: state.rtl.direction,
  formState: state.alertsSetup.formState,
  allOrganizations: state.organization.allOrganizations,
});

// Mapping the component's props to the related actions
const mapDispatchToProps = (dispatch) => ({
  setFormState: (data) => dispatch(alertsSetupActions.setFormState(data)),
  getAllTemplatesByOragnization: (data) =>
    dispatch(alertsSetupActions.getAllTemplatesByOragnization(data)),
});

// mapping actions via props
export default connect(mapStateToProps, mapDispatchToProps)(AlertsSetupForm);
