import React, { useState, useEffect } from "react";
import { connect } from "react-redux";
import { useTranslation } from "react-i18next";
import LoadingIcon from "mdi-react/LoadingIcon";
import { Col, Container, Row, Button } from "reactstrap";
import { AvForm, AvField } from "availity-reactstrap-validation";
import { organizationConstants } from "../../../../Constants";
import { SCREEN_ELEMENT_TYPES } from "../../../../../../system";
import { allSharedComponents } from "../../../../../../shared";
import { organizationActions } from "../../../../Redux/Actions";

//You can extract any shared component needed from here.
const { FormInputWrapper } = allSharedComponents;
const { COMPONENT_NAME, COMMUNICATION_CHANNEL_VIBER } = organizationConstants;

const SmsTab = (props) => {
  const { t } = useTranslation("common");

  const spinner = React.useCallback(
    (type) =>
      props.spinnerActions.findIndex((f) => f === COMPONENT_NAME + type),
    [props.spinnerActions]
  );

  const { model, formState, organizationId } = props;

  const [viberAlert, setViberAlert] = useState(false);
  const [fallBackToSms, setFallBackToSms] = useState(false);

  const handleSubmit = (event, values) => {
    let dataToSend;
    dataToSend = {
      ...values,
      organizationId: organizationId,
      isViberAlertActive: viberAlert,
      fallBackToSms: fallBackToSms,
    };

    // update case
    if (formState.communicationChannelViber.id) {
      props.updateCommunictionChannelViber(
        formState.communicationChannelViber.id,
        {
          ...dataToSend,
          id: formState.communicationChannelViber.id,
        },
        props.gridState
      );
    } //add case
    else {
      props.addCommunictionChannelViber({ ...dataToSend }, props.gridState);
    }
  };

  useEffect(() => {
    setViberAlert(formState.communicationChannelViber.isViberAlertActive);
    setFallBackToSms(formState.communicationChannelViber.fallBackToSms);
  }, [model, formState]);

  return (
    <Container>
      <Row>
        <Col>
          <AvForm
            className="form "
            id="communicationChannelViberForm"
            onValidSubmit={handleSubmit}
          >
            <div className="row m-0 tab__height tabs_scrollable">
              <div className="col-12">
                <div className="form__form-group">
                  <div className="form__form-group-field">
                    <div className="form__form-group-input-wrap">
                      <label
                        className="toggle-btn ml-0 mb-2"
                        htmlFor="viberAlert_toggle"
                      >
                        <span className="toggle__label mr-0">
                          {t("org_communication_viber_alert")}
                        </span>
                        <input
                          className="toggle-btn__input"
                          type="checkbox"
                          name="viberAlert_toggle"
                          id="viberAlert_toggle"
                          checked={viberAlert}
                          onChange={() => setViberAlert(!viberAlert)}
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
                label="org_communication_provider_name"
                itemName="field_org_communication_provider_name"
                itemType={SCREEN_ELEMENT_TYPES.FIELD}
              >
                <AvField
                  required={viberAlert}
                  type="text"
                  name="providerName"
                  className="input-height"
                  value={formState.communicationChannelViber.providerName}
                  disabled={model.disabled || !viberAlert}
                />
              </FormInputWrapper>
              <FormInputWrapper
                isRequired
                label="org_communication_viber_api_key"
                itemName="field_org_communication_viber_api_key"
                itemType={SCREEN_ELEMENT_TYPES.FIELD}
              >
                <AvField
                  required={viberAlert}
                  type="text"
                  name="apiKey"
                  className="input-height"
                  value={formState.communicationChannelViber.apiKey}
                  disabled={model.disabled || !viberAlert}
                />
              </FormInputWrapper>
              <FormInputWrapper
                isRequired
                label="org_communication_viber_url"
                itemName="field_org_communication_viber_url"
                itemType={SCREEN_ELEMENT_TYPES.FIELD}
              >
                <AvField
                  required={viberAlert}
                  type="url"
                  name="url"
                  className="input-height"
                  value={formState.communicationChannelViber.url}
                  disabled={model.disabled || !viberAlert}
                />
              </FormInputWrapper>
              <FormInputWrapper
                isRequired
                label="org_communication_viber_json_template"
                itemName="field_org_communication_viber_json_template"
                itemType={SCREEN_ELEMENT_TYPES.FIELD}
              >
                <AvField
                  required={viberAlert}
                  type="textarea"
                  name="jsonTemplate"
                  value={formState.communicationChannelViber.jsonTemplate}
                  disabled={model.disabled || !viberAlert}
                />
              </FormInputWrapper>
              <div className="col-12">
                <div className="form__form-group">
                  <div className="form__form-group-field">
                    <div className="form__form-group-input-wrap">
                      <label
                        className="toggle-btn ml-0 mb-2"
                        htmlFor="fallbackToSms_toggle"
                      >
                        <span className="toggle__label mr-0">
                          {t("org_communication_fallback_to_sms")}
                        </span>
                        <input
                          className="toggle-btn__input"
                          type="checkbox"
                          name="fallbackToSms_toggle"
                          id="fallbackToSms_toggle"
                          checked={fallBackToSms}
                          onChange={() => setFallBackToSms(!fallBackToSms)}
                          disabled={model.disabled || !viberAlert}
                        />
                        <span
                          disabled={model.disabled || !viberAlert}
                          className="toggle-btn__input-label switch__button disabled_switch ml-3 mr-3"
                        />
                      </label>
                    </div>
                  </div>
                </div>
              </div>
              <FormInputWrapper
                isRequired
                label="org_communication_viber_url"
                itemName="field_org_communication_viber_url"
                itemType={SCREEN_ELEMENT_TYPES.FIELD}
              >
                <AvField
                  required={viberAlert && fallBackToSms}
                  type="url"
                  name="smsUrl"
                  className="input-height"
                  value={formState.communicationChannelViber.smsUrl}
                  disabled={model.disabled || !viberAlert || !fallBackToSms}
                />
              </FormInputWrapper>
              <FormInputWrapper
                isRequired
                label="org_communication_viber_json_template"
                itemName="field_org_communication_viber_json_template"
                itemType={SCREEN_ELEMENT_TYPES.FIELD}
              >
                <AvField
                  required={viberAlert && fallBackToSms}
                  type="textarea"
                  name="smsJsonTemplate"
                  value={formState.communicationChannelViber.smsJsonTemplate}
                  disabled={model.disabled || !viberAlert || !fallBackToSms}
                />
              </FormInputWrapper>
            </div>
          </AvForm>
          <hr />
          {spinner(COMMUNICATION_CHANNEL_VIBER) > -1 ? (
            <div className="text-right mr-4">
              <div className="spinner submit-spinner">
                <LoadingIcon />
              </div>
            </div>
          ) : (
            <Button
              type="submit"
              color="success"
              form="communicationChannelViberForm"
              className={`btn btn-submit btn-success btn-sm ${
                props.rtl === "rtl" ? "pull-left" : "pull-right"
              } `}
              disabled={model.disabled}
            >
              {formState.communicationChannelViber.id
                ? t("update")
                : t("submit")}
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
  addCommunictionChannelViber: (data, gridState) =>
    dispatch(organizationActions.addCommunictionChannelViber(data, gridState)),
  updateCommunictionChannelViber: (id, data, gridState) =>
    dispatch(
      organizationActions.updateCommunictionChannelViber(id, data, gridState)
    ),
});

// mapping actions via props
export default connect(mapStateToProps, mapDispatchToProps)(SmsTab);
