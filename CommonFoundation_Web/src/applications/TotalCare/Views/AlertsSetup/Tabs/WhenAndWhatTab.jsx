import React, { useState, useEffect } from "react";
import { connect } from "react-redux";
import { toast } from "react-toastify";
import { useTranslation } from "react-i18next";
import ChevronLeftIcon from "mdi-react/ChevronLeftIcon";
import ChevronRightIcon from "mdi-react/ChevronRightIcon";
import { Container, Row, Col, Button } from "reactstrap";
import {
  AvForm,
  AvField,
  AvRadio,
  AvRadioGroup,
} from "availity-reactstrap-validation";
import { customToast, allSharedComponents } from "../../../../../shared";
import { alertsSetupActions } from "../../../Redux/Actions";
import CommunicationChannelComponent from "./AlertTemplate/CommunicationChannelComponent";

//You can extract any shared component needed from here.
const { CustomCheckbox } = allSharedComponents;

const WhenAndWhatTab = (props) => {
  const { t } = useTranslation("common");

  const [formName, setFormName] = useState("");
  const [isChecked, setIsChecked] = useState(
    props.formState.notification.ignoreAlert ? false : true
  );
  const [formFieldList, setFormFieldList] = useState([]);
  const [sendNotification, setSendNotification] = useState(true);
  const [triggerAfter, setTriggerAfter] = useState(
    props.formState.notification.triggerAfter
  );

  const handleSubmit = (event, values) => {
    setFormName("");
    if (
      formFieldList.some((list) => list.isEnable && list.alertTemplate === null)
    ) {
      customToast(t("please_select_template"), toast.TYPE.ERROR);
      return;
    }

    let dataToSend = {
      ...values,
      sendNotification: sendNotification,
      triggerAfter: triggerAfter,
      notificationAlertTemplate: formFieldList.filter(
        (x) => x.alertTemplate !== null
      ),
    };
    props.setFormState({
      ...props.formState,
      notification: { ...props.formState.notification, ...dataToSend },
    });
    props.nextStep();
  };

  useEffect(() => {
    if (formFieldList.length === 0 && props.allCommunicationChannel) {
      const channels = [];
      props.allCommunicationChannel.forEach((c) => {
        channels.push({
          communicationChannelId: c.id,
          commnunicationChannelName: c.name,
          alertTemplateId: null,
          alertTemplate: null,
          isEnable: false,
          isResolution: false,
        });
      });
      setFormFieldList(channels);
    }
    // eslint-disable-next-line
  }, [props.allCommunicationChannel]);

  useEffect(() => {
    setSendNotification(props.formState.notification.sendNotification);
    if (
      formFieldList.length > 1 &&
      props.formState.notification.notificationAlertTemplate.length > 0
    ) {
      const list = [...formFieldList];
      props.formState.notification.notificationAlertTemplate.forEach((x) => {
        if (x.alertTemplate) {
          const itemIndex = list.findIndex(
            (f) =>
              f.communicationChannelId ===
              (x.alertTemplate && x.alertTemplate.communicationChannelId)
          );

          if (itemIndex !== -1 && !x.isResolution) {
            list[itemIndex].communicationChannelId =
              x.alertTemplate.communicationChannelId;
            list[itemIndex].alertTemplateId = x.alertTemplateId;
            list[itemIndex].alertTemplate = x.alertTemplate;
            list[itemIndex].isEnable = x.isEnable;
          }
        }
      });

      if (formFieldList.length > 1 && props.allTemplates.length > 0) {
        list.forEach((x, i) => {
          if (x.alertTemplate) {
            const isTemplate = props.allTemplates.some(
              (f) => f.id === x.alertTemplate.id
            );
            if (isTemplate) {
              list[i].communicationChannelId =
                x.alertTemplate.communicationChannelId;
              list[i].alertTemplateId = x.alertTemplateId;
              list[i].alertTemplate = x.alertTemplate;
              list[i].isEnable = x.isEnable;
            } else {
              list[i].communicationChannelId =
                x.alertTemplate.communicationChannelId;
              list[i].alertTemplateId = null;
              list[i].alertTemplate = null;
              list[i].isEnable = false;
            }
          }
        });
      }
      setFormFieldList(list);
    }
    // eslint-disable-next-line
  }, [props.model, props.formState]);

  return (
    <Container>
      <Row>
        <Col>
          <AvForm
            id="whenAndWhatForm"
            className="form"
            onValidSubmit={(event, values) => {
              if (formName === "whenAndWhatForm") handleSubmit(event, values);
            }}
          >
            <div className="tab__height row m-0 tabs_scrollable">
              <div className="col-12">
                <div className="form__form-group">
                  <div className="form__form-group-field">
                    <div className="form__form-group-input-wrap">
                      <label
                        className="toggle-btn ml-0 mb-2"
                        htmlFor="sendNotification_toggle"
                      >
                        <span className="toggle__label mr-0">
                          {t("alerts_setup_send_notifications")}
                        </span>
                        <input
                          className="toggle-btn__input"
                          type="checkbox"
                          name="sendNotification_toggle"
                          id="sendNotification_toggle"
                          checked={sendNotification}
                          onChange={() =>
                            setSendNotification(!sendNotification)
                          }
                          disabled={props.model.disabled}
                        />
                        <span className="toggle-btn__input-label switch__button ml-3 mr-3" />
                      </label>
                    </div>
                  </div>
                </div>
              </div>
              <div className="col-12">
                <div className="form__form-group">
                  <div className="form__form-group-field">
                    <div className="form__form-group-input-wrap">
                      <AvRadioGroup
                        required
                        className="bg__img__none p-0"
                        name="uponTriggered"
                        value={props.formState.notification.uponTriggered}
                      >
                        <AvRadio
                          className="radio-button"
                          label={t("alert_setup_upon_triggered")}
                          value={1}
                          disabled={props.model.disabled}
                        />

                        <AvRadio
                          className="radio-button"
                          label={
                            <div className="d-flex align-items-baseline">
                              {t("alert_setup_still_triggered")}
                              <span className="mr-2 ml-2">
                                <AvField
                                  type="number"
                                  min="1"
                                  max="1440"
                                  name="triggerAfter"
                                  value={triggerAfter}
                                  onChange={(e) =>
                                    setTriggerAfter(e.target.value)
                                  }
                                  disabled={props.model.disabled}
                                  style={{ height: "27px" }}
                                />
                              </span>
                              {t("minutes")}
                            </div>
                          }
                          value={2}
                          disabled={props.model.disabled}
                        />
                      </AvRadioGroup>
                    </div>
                  </div>
                </div>
              </div>
              <div className="col-12">
                <div className="form__form-group">
                  <div className="form__form-group-field">
                    <div className="form__form-group-input-wrap">
                      <CustomCheckbox
                        id="ignoreAlert"
                        name="ignoreAlert"
                        value={props.formState.notification.ignoreAlert}
                        disabled={props.model.disabled}
                        className="custom-control custom-checkbox z-index"
                        onClick={(e) =>
                          setIsChecked(e.target.checked ? false : true)
                        }
                      >
                        <div className="d-flex align-items-baseline">
                          {t("alert_setup_ignore_alert")}
                          <span className="mr-2 ml-2">
                            <AvField
                              required={!isChecked}
                              type="number"
                              min="1"
                              max="1440"
                              name="ignoreAlertTime"
                              value={
                                props.formState.notification.ignoreAlertTime
                              }
                              disabled={props.model.disabled || isChecked}
                              style={{ height: "27px" }}
                            />
                          </span>
                          {t("minutes")}
                        </div>
                      </CustomCheckbox>
                    </div>
                  </div>
                </div>
              </div>
              <div className="col-12">
                <div className="form__form-group">
                  <span className="form__form-group-label">
                    {t("alert_setup_send_notification_during")}
                  </span>
                  <div className="form__form-group-field">
                    <div className="form__form-group-input-wrap">
                      <AvRadioGroup
                        inline
                        required
                        className="bg__img__none p-0"
                        name="alertWorkingScheduleId"
                        value={
                          props.formState.notification.alertWorkingScheduleId
                        }
                      >
                        <AvRadio
                          className="radio-button"
                          label={t("alert_setup_location_ws")}
                          value={1}
                          disabled={props.model.disabled}
                        />
                        <AvRadio
                          className="radio-button"
                          label={t("alert_setup_sp_ws")}
                          value={2}
                          disabled={props.model.disabled}
                        />
                        <AvRadio
                          className="radio-button"
                          label={t("alert_setup_24_7")}
                          value={3}
                          disabled={props.model.disabled}
                        />
                      </AvRadioGroup>
                    </div>
                  </div>
                </div>
              </div>
              <CommunicationChannelComponent
                {...props}
                name="whenAndwhat"
                setFormName={setFormName}
                formFieldList={formFieldList}
                setFormFieldList={setFormFieldList}
              />
            </div>
          </AvForm>
          <hr />
          <div className="tabs_spinner">
            <Button
              type="button"
              color="success"
              className="icon btn btn-prev btn-success btn-sm pull-left"
              onClick={props.previousStep}
              disabled={props.model.disabled}
            >
              <p>
                <ChevronLeftIcon /> {t("previous")}
              </p>
            </Button>
            <Button
              type="submit"
              color="success"
              form="whenAndWhatForm"
              className="icon icon--right btn btn-next btn-success btn-sm pull-right"
              disabled={props.model.disabled}
              onClick={() => setFormName("whenAndWhatForm")}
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
const mapStateToProps = (state) => {
  return {
    formState: state.alertsSetup.formState,
    allTemplates: state.alertsSetup.allTemplates,
    allCommunicationChannel: state.alertTemplates.allCommunicationChannel,
  };
};

// Mapping the component's props to the related actions
const mapDispatchToProps = (dispatch) => {
  return {
    setFormState: (data) => dispatch(alertsSetupActions.setFormState(data)),
  };
};

//mapping actions via props
export default connect(mapStateToProps, mapDispatchToProps)(WhenAndWhatTab);
