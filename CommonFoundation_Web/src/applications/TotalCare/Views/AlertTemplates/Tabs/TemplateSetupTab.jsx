import React, { useState } from "react";
import Select from "react-select";
import { connect } from "react-redux";
import { useTranslation } from "react-i18next";
import { Col, Container, Row, Button } from "reactstrap";
import ChevronRightIcon from "mdi-react/ChevronRightIcon";
import {
  AvForm,
  AvField,
  AvRadio,
  AvRadioGroup,
} from "availity-reactstrap-validation";
import {
  allSharedComponents,
  addInvalidationProperty,
  removeValidationProperty,
} from "../../../../../shared";
import { SCREEN_ELEMENT_TYPES } from "../../../../../system";
import { alertTemplatesActions } from "../../../Redux/Actions";
import { CustomStyle } from "../../../../../shared/components/Multi-Select-Custom-Style/CustomStyle";
import { useEffect } from "react";

//You can extract any shared component needed from here.
const { FormInputWrapper, CustomCheckbox } = allSharedComponents;

const TemplateSetupTab = (props) => {
  const { t } = useTranslation("common");

  const [selectedOrganization, setSelectedOrganization] = useState(null);

  const handleSubmit = (event, values) => {
    if (selectedOrganization === null) {
      return;
    }
    let dataToSend = {
      ...values,
      organization: selectedOrganization,
    };
    props.setFormState({ ...props.formState, ...dataToSend });
    props.nextTab();
  };

  useEffect(() => {
    setSelectedOrganization(props.formState.organization);
  }, [props.model, props.formState]);

  return (
    <Container>
      <Row>
        <Col>
          <AvForm
            id="templateSetupForm"
            className="form"
            onValidSubmit={handleSubmit}
          >
            <div className="tab__height row m-0 tabs_scrollable">
              <FormInputWrapper
                isRequired
                label="alert_templates_code"
                itemType={SCREEN_ELEMENT_TYPES.FIELD}
                itemName="field_alert_templates_code"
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
                label="alert_templates_name"
                itemType={SCREEN_ELEMENT_TYPES.FIELD}
                itemName="field_alert_templates_name"
              >
                <AvField
                  required
                  type="text"
                  maxLength="50"
                  name="shortDescription"
                  className="input-height"
                  value={props.formState.shortDescription}
                  disabled={props.model.disabled}
                />
              </FormInputWrapper>
              <FormInputWrapper
                isRequired
                label="alert_templates_desc"
                itemType={SCREEN_ELEMENT_TYPES.FIELD}
                itemName="field_alert_templates_desc"
              >
                <AvField
                  required
                  type="text"
                  maxLength="50"
                  name="longDescription"
                  className="input-height"
                  value={props.formState.longDescription}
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
                label="alert_templates_template_for"
                isRequired
                itemType={SCREEN_ELEMENT_TYPES.FIELD}
                itemName="field_alert_templates_template_for"
              >
                <AvRadioGroup
                  className="bg__img__none"
                  inline
                  name="communicationChannelId"
                  required
                  value={props.formState.communicationChannelId}
                >
                  {props.allCommunicationChannel.map((item) => (
                    <AvRadio
                      className="radio-button ml-1"
                      label={item.name}
                      value={item.id}
                      disabled={
                        props.model.disabled ||
                        props.formState.isDefaultTemplate
                      }
                    />
                  ))}
                </AvRadioGroup>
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
            form="templateSetupForm"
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
  formState: state.alertTemplates.formState,
  allOrganizations: state.organization.allOrganizations,
  allCommunicationChannel: state.alertTemplates.allCommunicationChannel,
});

// Mapping the component's props to the related actions
const mapDispatchToProps = (dispatch) => ({
  setFormState: (data) => dispatch(alertTemplatesActions.setFormState(data)),
});

// mapping actions via props
export default connect(mapStateToProps, mapDispatchToProps)(TemplateSetupTab);
