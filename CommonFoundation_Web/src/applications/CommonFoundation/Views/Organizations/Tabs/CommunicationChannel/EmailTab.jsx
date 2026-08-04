import React, { useEffect, useState } from "react";
import Select from "react-select";
import { connect } from "react-redux";
import { useTranslation } from "react-i18next";
import LoadingIcon from "mdi-react/LoadingIcon";
import { Col, Container, Row, Button } from "reactstrap";
import { AvForm, AvField } from "availity-reactstrap-validation";
import {
  connectSecurityOptions,
  organizationConstants,
} from "../../../../Constants";
import {
  allSharedComponents,
  addInvalidationProperty,
  removeValidationProperty,
} from "../../../../../../shared";
import { SCREEN_ELEMENT_TYPES } from "../../../../../../system";
import { organizationActions } from "../../../../Redux/Actions";
import { CustomStyle } from "../../../../../../shared/components/Multi-Select-Custom-Style/CustomStyle";

//You can extract any shared component needed from here.
const { FormInputWrapper, CustomCheckbox } = allSharedComponents;
const { COMPONENT_NAME, COMMUNICATION_CHANNEL_EMAIL } = organizationConstants;

const EmailTab = (props) => {
  const { t } = useTranslation("common");

  const spinner = React.useCallback(
    (type) =>
      props.spinnerActions.findIndex((f) => f === COMPONENT_NAME + type),
    [props.spinnerActions]
  );

  const { model, formState, organizationId } = props;

  const [showPassword, setShowPassword] = useState(false);
  const [emailAlert, setEmailAlert] = useState(false);
  const [connectionSecurity, setConnectionSecurity] = useState(null);

  const handleSubmit = (event, values) => {
    let dataToSend;

    if (emailAlert && connectionSecurity === null) return;
    dataToSend = {
      ...values,
      port: values.port === "" ? null : values.port,
      organizationId: organizationId,
      isEmailAlertActive: emailAlert,
      connectionSecurityId: connectionSecurity ? connectionSecurity.id : null,
    };

    // update case
    if (formState.communicationChannelEmail.id) {
      props.updateCommunictionChannelEmail(
        formState.communicationChannelEmail.id,
        {
          ...dataToSend,
          id: formState.communicationChannelEmail.id,
        },
        props.gridState
      );
    } //add case
    else {
      props.addCommunictionChannelEmail({ ...dataToSend }, props.gridState);
    }
  };

  useEffect(() => {
    setEmailAlert(formState.communicationChannelEmail.isEmailAlertActive);
    setConnectionSecurity(
      formState.communicationChannelEmail.connectionSecurity
    );
  }, [model, formState]);

  useEffect(() => {
    if (!emailAlert) {
      let x = document.getElementsByClassName("css-18mo7jh-control")[0];
      if (x) {
        x.removeAttribute("style");
      }
    }
  }, [emailAlert]);

  return (
    <Container>
      <Row>
        <Col>
          <AvForm
            className="form "
            id="communicationChannelEmailForm"
            onValidSubmit={handleSubmit}
          >
            <div className="row m-0 tab__height tabs_scrollable">
              <div className="col-12">
                <div className="form__form-group">
                  <div className="form__form-group-field">
                    <div className="form__form-group-input-wrap">
                      <label
                        className="toggle-btn ml-0 mb-2"
                        htmlFor="emailAlert_toggle"
                      >
                        <span className="toggle__label mr-0">
                          {t("org_communication_email_alert")}
                        </span>
                        <input
                          className="toggle-btn__input"
                          type="checkbox"
                          name="emailAlert_toggle"
                          id="emailAlert_toggle"
                          checked={emailAlert}
                          onChange={() => setEmailAlert(!emailAlert)}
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
                label="org_communication_smtp_server"
                itemName="field_org_communication_smtp_server"
                itemType={SCREEN_ELEMENT_TYPES.FIELD}
              >
                <AvField
                  required={emailAlert}
                  type="text"
                  name="smtpServer"
                  maxLength="50"
                  className="input-height"
                  value={formState.communicationChannelEmail.smtpServer}
                  disabled={model.disabled || !emailAlert}
                  validate={{
                    required: { value: true },
                    pattern: {
                      value:
                        /(^[A-Za-z0-9-]+\.[A-Za-z0-9-]+\.[A-Za-z0-9-]+$)|((^[A-Za-z0-9-]+\.[A-Za-z0-9-]+\.[A-Za-z0-9-]+\.[A-Za-z0-9-]+$))/,
                    },
                  }}
                />
              </FormInputWrapper>
              <FormInputWrapper
                isRequired
                label="org_communication_connection_security"
                itemType={SCREEN_ELEMENT_TYPES.FIELD}
                itemName="field_org_communication_connection_security"
              >
                <Select
                  styles={CustomStyle}
                  name="connectionSecurityId"
                  options={connectSecurityOptions}
                  value={connectionSecurity}
                  onChange={(e) => {
                    setConnectionSecurity(e);
                  }}
                  maxMenuHeight={200}
                  getOptionLabel={(x) => x.name}
                  getOptionValue={(x) => x.id}
                  className="z-index3"
                  classNamePrefix=""
                  isDisabled={model.disabled || !emailAlert}
                  onBlur={() =>
                    addInvalidationProperty(
                      connectionSecurity ? connectionSecurity : [],
                      0
                    )
                  }
                  onMenuOpen={() =>
                    removeValidationProperty(
                      connectionSecurity ? connectionSecurity : [],
                      0
                    )
                  }
                />
              </FormInputWrapper>
              <FormInputWrapper
                isRequired
                label="org_communication_port"
                itemName="field_org_communication_port"
                itemType={SCREEN_ELEMENT_TYPES.FIELD}
              >
                <AvField
                  required={emailAlert}
                  type="number"
                  name="port"
                  min="1"
                  max="999999"
                  className="input-height"
                  value={formState.communicationChannelEmail.port}
                  disabled={model.disabled || !emailAlert}
                />
              </FormInputWrapper>
              <FormInputWrapper
                isRequired
                label="org_communication_username"
                itemName="field_org_communication_username"
                itemType={SCREEN_ELEMENT_TYPES.FIELD}
              >
                <AvField
                  required={emailAlert}
                  type="text"
                  name="username"
                  maxLength="200"
                  className="input-height"
                  value={formState.communicationChannelEmail.username}
                  disabled={model.disabled || !emailAlert}
                />
              </FormInputWrapper>
              <FormInputWrapper
                isRequired
                label="org_communication_password"
                itemName="field_org_communication_password"
                itemType={SCREEN_ELEMENT_TYPES.FIELD}
              >
                <AvField
                  required={emailAlert}
                  type={showPassword ? "text" : "password"}
                  name="password"
                  maxLength="200"
                  className="input-height"
                  onClick={() => setShowPassword(true)}
                  onBlur={() => setShowPassword(false)}
                  value={formState.communicationChannelEmail.password}
                  disabled={model.disabled || !emailAlert}
                />
              </FormInputWrapper>
              <FormInputWrapper
                isRequired
                label="org_communication_sender_mail"
                itemName="field_org_communication_sender_mail"
                itemType={SCREEN_ELEMENT_TYPES.FIELD}
              >
                <AvField
                  required={emailAlert}
                  type="email"
                  name="senderEmail"
                  maxLength="50"
                  className="input-height"
                  value={formState.communicationChannelEmail.senderEmail}
                  disabled={model.disabled || !emailAlert}
                />
              </FormInputWrapper>
              <FormInputWrapper
                label="org_communication_user_secure_authentication"
                itemName="field_org_communication_user_secure_authentication"
                itemType={SCREEN_ELEMENT_TYPES.FIELD}
              >
                <CustomCheckbox
                  id="userSecureAuthentication"
                  name="userSecureAuthentication"
                  value={
                    formState.communicationChannelEmail.userSecureAuthentication
                  }
                  checked={
                    formState.communicationChannelEmail.userSecureAuthentication
                  }
                  disabled={model.disabled || !emailAlert}
                  className="custom-control custom-checkbox z-index"
                />
              </FormInputWrapper>
            </div>
          </AvForm>
          <hr />
          {spinner(COMMUNICATION_CHANNEL_EMAIL) > -1 ? (
            <div className="text-right mr-4">
              <div className="spinner submit-spinner">
                <LoadingIcon />
              </div>
            </div>
          ) : (
            <Button
              type="submit"
              color="success"
              form="communicationChannelEmailForm"
              className={`btn btn-submit btn-success btn-sm ${
                props.rtl === "rtl" ? "pull-left" : "pull-right"
              } `}
              disabled={model.disabled}
              onClick={() => addInvalidationProperty([], 0)}
            >
              {props.formState.communicationChannelEmail.id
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
  organizationId: state.organization.organizationId,
  formState: state.organization.formState,
  spinnerActions: state.system.spinnerActions,
});

// Mapping the component's props to the related actions
const mapDispatchToProps = (dispatch) => ({
  addCommunictionChannelEmail: (data, gridState) =>
    dispatch(organizationActions.addCommunictionChannelEmail(data, gridState)),
  updateCommunictionChannelEmail: (id, data, gridState) =>
    dispatch(
      organizationActions.updateCommunictionChannelEmail(id, data, gridState)
    ),
});

// mapping actions via props
export default connect(mapStateToProps, mapDispatchToProps)(EmailTab);
