import React, { useEffect, useState } from "react";
import Select from "react-select";
import { connect } from "react-redux";
import { useTranslation } from "react-i18next";
import LoadingIcon from "mdi-react/LoadingIcon";
import { Col, Container, Row, Button } from "reactstrap";
import { AvForm, AvField } from "availity-reactstrap-validation";
import { encodingOptions, organizationConstants } from "../../../../Constants";
import {
  allSharedComponents,
  addInvalidationProperty,
  removeValidationProperty,
} from "../../../../../../shared";
import { SCREEN_ELEMENT_TYPES } from "../../../../../../system";
import { organizationActions } from "../../../../Redux/Actions";
import { CustomStyle } from "../../../../../../shared/components/Multi-Select-Custom-Style/CustomStyle";

//You can extract any shared component needed from here.
const { FormInputWrapper } = allSharedComponents;
const { COMPONENT_NAME, COMMUNICATION_CHANNEL_SMS } = organizationConstants;

const SmsTab = (props) => {
  const { t } = useTranslation("common");

  const spinner = React.useCallback(
    (type) =>
      props.spinnerActions.findIndex((f) => f === COMPONENT_NAME + type),
    [props.spinnerActions]
  );

  const { model, formState, organizationId } = props;

  const [smsAlert, setSmsAlert] = useState(false);
  const [encoding, setEncoding] = useState(null);

  const handleSubmit = (event, values) => {
    let dataToSend;

    if (smsAlert && encoding === null) return;
    dataToSend = {
      ...values,
      organizationId: organizationId,
      isSmsAlertActive: smsAlert,
      encodingId: encoding ? encoding.id : null,
    };

    // update case
    if (formState.communicationChannelSms.id) {
      props.updateCommunictionChannelSms(
        formState.communicationChannelSms.id,
        {
          ...dataToSend,
          id: formState.communicationChannelSms.id,
        },
        props.gridState
      );
    } //add case
    else {
      props.addCommunictionChannelSms({ ...dataToSend }, props.gridState);
    }
  };

  useEffect(() => {
    setSmsAlert(formState.communicationChannelSms.isSmsAlertActive);
    setEncoding(formState.communicationChannelSms.encoding);
  }, [model, formState]);

  useEffect(() => {
    if (!smsAlert) {
      let x = document.getElementsByClassName("css-18mo7jh-control");
      if (x.length !== 0) {
        x.length > 1
          ? x[1].removeAttribute("style")
          : x[0].removeAttribute("style");
      }
    }
  }, [smsAlert]);

  return (
    <Container>
      <Row>
        <Col>
          <AvForm
            className="form "
            id="communicationChannelSmsForm"
            onValidSubmit={handleSubmit}
          >
            <div className="row m-0 tab__height tabs_scrollable">
              <div className="col-12">
                <div className="form__form-group">
                  <div className="form__form-group-field">
                    <div className="form__form-group-input-wrap">
                      <label
                        className="toggle-btn ml-0 mb-2"
                        htmlFor="smsAlert_toggle"
                      >
                        <span className="toggle__label mr-0">
                          {t("org_communication_sms_alert")}
                        </span>
                        <input
                          className="toggle-btn__input"
                          type="checkbox"
                          name="smsAlert_toggle"
                          id="smsAlert_toggle"
                          checked={smsAlert}
                          onChange={() => setSmsAlert(!smsAlert)}
                          disabled={model.disabled}
                        />
                        <span
                          disabled={model.disabled}
                          className="toggle-btn__input-label switch__button disabled_switch ml-3 mr-3"
                        />
                      </label>
                    </div>
                  </div>
                </div>
              </div>

              <FormInputWrapper
                isRequired
                label="org_communication_encoding"
                itemType={SCREEN_ELEMENT_TYPES.FIELD}
                itemName="field_org_communication_encoding"
              >
                <Select
                  styles={CustomStyle}
                  name="connectionSecurityId"
                  options={encodingOptions}
                  value={encoding}
                  onChange={(e) => {
                    setEncoding(e);
                  }}
                  maxMenuHeight={200}
                  getOptionLabel={(x) => x.name}
                  getOptionValue={(x) => x.id}
                  className="z-index3"
                  classNamePrefix=""
                  isDisabled={model.disabled || !smsAlert}
                  onBlur={() =>
                    addInvalidationProperty(encoding ? encoding : [], 1)
                  }
                  onMenuOpen={() =>
                    removeValidationProperty(encoding ? encoding : [], 0)
                  }
                />
              </FormInputWrapper>
              <FormInputWrapper
                isRequired
                label="org_communication_sms_api_key"
                itemName="field_org_communication_sms_api_key"
                itemType={SCREEN_ELEMENT_TYPES.FIELD}
              >
                <AvField
                  required={smsAlert}
                  type="text"
                  name="apiKey"
                  className="input-height"
                  value={formState.communicationChannelSms.apiKey}
                  disabled={model.disabled || !smsAlert}
                />
              </FormInputWrapper>
              <FormInputWrapper
                isRequired
                label="org_communication_sms_url"
                itemName="field_org_communication_sms_url"
                itemType={SCREEN_ELEMENT_TYPES.FIELD}
              >
                <AvField
                  required={smsAlert}
                  type="url"
                  name="url"
                  className="input-height"
                  value={formState.communicationChannelSms.url}
                  disabled={model.disabled || !smsAlert}
                />
              </FormInputWrapper>
              <FormInputWrapper
                isRequired
                label="org_communication_sms_json_template"
                itemName="field_org_communication_sms_json_template"
                itemType={SCREEN_ELEMENT_TYPES.FIELD}
              >
                <AvField
                  required={smsAlert}
                  type="textarea"
                  name="jsonTemplate"
                  value={formState.communicationChannelSms.jsonTemplate}
                  disabled={model.disabled || !smsAlert}
                />
              </FormInputWrapper>
            </div>
          </AvForm>
          <hr />
          {spinner(COMMUNICATION_CHANNEL_SMS) > -1 ? (
            <div className="text-right mr-4">
              <div className="spinner submit-spinner">
                <LoadingIcon />
              </div>
            </div>
          ) : (
            <Button
              type="submit"
              color="success"
              form="communicationChannelSmsForm"
              className={`btn btn-submit btn-success btn-sm ${
                props.rtl === "rtl" ? "pull-left" : "pull-right"
              } `}
              disabled={model.disabled}
              onClick={() => addInvalidationProperty([], 1)}
            >
              {formState.communicationChannelSms.id ? t("update") : t("submit")}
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
  formState: state.organization.formState,
  organizationId: state.organization.organizationId,
  spinnerActions: state.system.spinnerActions,
});

// Mapping the component's props to the related actions
const mapDispatchToProps = (dispatch) => ({
  addCommunictionChannelSms: (data, gridState) =>
    dispatch(organizationActions.addCommunictionChannelSms(data, gridState)),
  updateCommunictionChannelSms: (id, data, gridState) =>
    dispatch(
      organizationActions.updateCommunictionChannelSms(id, data, gridState)
    ),
});

// mapping actions via props
export default connect(mapStateToProps, mapDispatchToProps)(SmsTab);
