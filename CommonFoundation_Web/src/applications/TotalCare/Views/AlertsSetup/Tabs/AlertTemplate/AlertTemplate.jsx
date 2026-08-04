import React, { useState, useEffect } from "react";
import Select from "react-select";
import { connect } from "react-redux";
import classnames123 from "classnames";
import { toast } from "react-toastify";
import { useTranslation } from "react-i18next";
import LoadingIcon from "mdi-react/LoadingIcon";
import {
  Col,
  Container,
  Row,
  Button,
  TabContent,
  TabPane,
  Nav,
  NavItem,
  NavLink,
  ButtonToolbar,
} from "reactstrap";
import {
  AvForm,
  AvField,
  AvRadio,
  AvRadioGroup,
} from "availity-reactstrap-validation";
import {
  customToast,
  allSharedComponents,
  addInvalidationClass,
  checkOnBlurValidation,
} from "../../../../../../shared";
import { alertsSetupConstants } from "../../../../Constants";
import { SCREEN_ELEMENT_TYPES } from "../../../../../../system";
import { alertsSetupActions } from "../../../../Redux/Actions";
import draftToHtml from "draftjs-to-html";

//You can extract any shared component needed from here.
const { Protect, FormInputWrapper, TextEditor } = allSharedComponents;

const { COMPONENT_NAME, ADD_ALERT_TEMPLATE } = alertsSetupConstants;

const AlertTemplate = (props) => {
  const { t } = useTranslation("common");

  const spinner = React.useCallback(
    (type) =>
      props.spinnerActions.findIndex((f) => f === COMPONENT_NAME + type),
    [props.spinnerActions]
  );

  const [value, setValue] = useState(null);
  const [subjectValue, setSubjectValue] = useState("");
  const [contentState, setContentState] = useState(null);
  const [isSubjectField, setIsSubjectField] = useState(false);
  const [selectedOrganization, setSelectedOrganization] = useState(
    props.formModel.organization
  );

  const [activeTab, setActiveTab] = useState("templateSetupTab");
  const toggleTab = (tab) => {
    if (activeTab !== tab) setActiveTab(tab);
  };

  const onChange = (items) => {
    setValue(items);
    setContentState(null);
    setIsSubjectField(false);
  };

  const addEditorStateHandler = (event) => {
    if (isSubjectField) {
      setSubjectValue(`${subjectValue} ${event.target.value}`);
    } else {
      setContentState(event.target.value);
    }
  };

  const handleSubmit = (event, values) => {
    if (selectedOrganization === null) {
      return;
    }
    if (
      (props.formModel.communicationChannelId === 1 && subjectValue === "") ||
      (value.blocks.length === 1 && value.blocks[0].text === "")
    ) {
      customToast(t("please_fill_required_fields"), toast.TYPE.ERROR);
      setActiveTab("templateFormatTab");
      return;
    }
    const dataToSend = {
      ...values,
      organizationId: selectedOrganization ? selectedOrganization.id : null,
      communicationChannelEmail:
        props.formModel.communicationChannelId === 1
          ? {
              subject: subjectValue,
              body: JSON.stringify(value),
              htmlBody: draftToHtml(value),
            }
          : null,
      communicationChannelSMS:
        props.formModel.communicationChannelId === 2
          ? {
              body: JSON.stringify(value),
              text: value.blocks.map((item) => item.text).join(" "),
              htmlBody: draftToHtml(value),
            }
          : null,
      communicationChannelVIBER:
        props.formModel.communicationChannelId === 3
          ? {
              body: JSON.stringify(value),
              text: value.blocks.map((item) => item.text).join(" "),
              htmlBody: draftToHtml(value),
            }
          : null,
    };
    props.addAlertTemplateItem({ ...dataToSend });
  };

  useEffect(() => {
    if (props.formModel.communicationChannelEmail) {
      setContentState(
        JSON.parse(props.formModel.communicationChannelEmail.body)
      );
      setSubjectValue(props.formModel.communicationChannelEmail.subject);
    } else if (props.formModel.communicationChannelSMS) {
      setContentState(JSON.parse(props.formModel.communicationChannelSMS.body));
    } else if (props.formModel.communicationChannelVIBER) {
      setContentState(
        JSON.parse(props.formModel.communicationChannelVIBER.body)
      );
    }
  }, [props.formModel]);

  return (
    <Container>
      <Row>
        <Col>
          <Nav tabs className="mb-2">
            <NavItem className="cursor_pointer">
              <NavLink
                className={classnames123({
                  active: activeTab === "templateSetupTab",
                })}
                onClick={() => {
                  toggleTab("templateSetupTab");
                }}
              >
                {t("alert_templates_template_setup")}
              </NavLink>
            </NavItem>
            <NavItem className="cursor_pointer">
              <NavLink
                className={classnames123({
                  active: activeTab === "templateFormatTab",
                })}
                onClick={() => {
                  toggleTab("templateFormatTab");
                }}
              >
                {t("alert_templates_template_format")}
              </NavLink>
            </NavItem>
          </Nav>
          <TabContent activeTab={activeTab}>
            <TabPane tabId="templateSetupTab">
              <div className="form-height scrollable">
                <AvForm
                  id="alertTemplateForm"
                  className="form"
                  onValidSubmit={handleSubmit}
                >
                  <div className="row m-0">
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
                        value={props.formModel.code}
                        disabled={props.formModel.disabled}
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
                        value={props.formModel.shortDescription}
                        disabled={props.formModel.disabled}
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
                        value={props.formModel.longDescription}
                        disabled={props.formModel.disabled}
                      />
                    </FormInputWrapper>
                    <FormInputWrapper
                      label="organizations"
                      isRequired
                      itemType={SCREEN_ELEMENT_TYPES.FIELD}
                      itemName="field_organizaionId"
                    >
                      <Select
                        required
                        name="organizaionId"
                        options={[...props.formState.organizations]}
                        value={selectedOrganization}
                        onBlur={(e) =>
                          checkOnBlurValidation(e, selectedOrganization, 0)
                        }
                        onChange={(e) => {
                          setSelectedOrganization(e);
                        }}
                        maxMenuHeight={200}
                        getOptionLabel={(x) => t(x.name)}
                        getOptionValue={(x) => x.id}
                        className="react-select"
                        placeholder={t("select")}
                        classNamePrefix="react-select"
                        isDisabled={props.formModel.disabled}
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
                        value={props.formModel.communicationChannelId}
                      >
                        {props.allCommunicationChannel.map((item, i) => (
                          <AvRadio
                            className="radio-button ml-1"
                            label={item.name}
                            value={item.id}
                            disabled={true}
                            key={`reminderAlertRadio-${i}`}
                          />
                        ))}
                      </AvRadioGroup>
                    </FormInputWrapper>
                  </div>
                </AvForm>
              </div>
            </TabPane>
            <TabPane tabId="templateFormatTab">
              <div className="form-height scrollable">
                {props.formModel.communicationChannelId === 1 ? (
                  <>
                    <div className=" col-md-12 col-sm-12 col-12">
                      <div className="form__form-group mb-2">
                        <span className="form__form-group-label">
                          {t("alert_templates_subject")}
                        </span>
                        <span className="required-class"> *</span>
                        <div className="form__form-group-field">
                          <div className="form__form-group-input-wrap">
                            <Protect
                              itemType={SCREEN_ELEMENT_TYPES.FIELD}
                              itemName="field_alert_templates_subject"
                            >
                              <AvField
                                required
                                type="text"
                                name="subject"
                                className="input-height"
                                value={subjectValue}
                                disabled={props.formModel.disabled}
                                onChange={(e) =>
                                  setSubjectValue(e.target.value)
                                }
                                onClick={() => setIsSubjectField(true)}
                              />
                            </Protect>
                          </div>
                        </div>
                      </div>
                    </div>
                    <div className=" col-md-12 col-sm-12 col-12">
                      <div className="form__form-group mb-2">
                        <span className="form__form-group-label">
                          {t("alert_templates_body")}
                        </span>
                        <span className="required-class"> *</span>
                        <div className="form__form-group-field">
                          <div className="form__form-group-input-wrap">
                            <Protect
                              itemType={SCREEN_ELEMENT_TYPES.FIELD}
                              itemName="field_alert_templates_body"
                            >
                              <TextEditor
                                onChange={onChange}
                                contentState={contentState}
                                disabled={props.formModel.disabled}
                              />
                            </Protect>
                          </div>
                        </div>
                      </div>
                    </div>
                    <div className=" col-md-12 col-sm-12 col-12">
                      <ButtonToolbar>
                        {props.communicationChannelDynamicFields.map((item) => (
                          <Button
                            type="button"
                            color="primary"
                            size="sm"
                            className="dynamic-field"
                            value={item.value}
                            onClick={addEditorStateHandler}
                            disabled={props.formModel.disabled}
                          >
                            {item.label}
                          </Button>
                        ))}
                      </ButtonToolbar>
                    </div>
                  </>
                ) : props.formModel.communicationChannelId === 2 ? (
                  <>
                    <div className=" col-md-12 col-sm-12 col-12">
                      <div className="form__form-group mb-2">
                        <span className="form__form-group-label">
                          {t("alert_templates_sms")}
                        </span>
                        <span className="required-class"> *</span>
                        <div className="form__form-group-field">
                          <div className="form__form-group-input-wrap">
                            <Protect
                              itemType={SCREEN_ELEMENT_TYPES.FIELD}
                              itemName="field_alert_templates_body"
                            >
                              <TextEditor
                                onChange={onChange}
                                contentState={contentState}
                                maxChar={160}
                                disabled={props.formModel.disabled}
                              />
                            </Protect>
                          </div>
                        </div>
                      </div>
                    </div>
                    <div className=" col-md-12 col-sm-12 col-12">
                      <ButtonToolbar>
                        {props.communicationChannelDynamicFields.map(
                          (item) =>
                            item.id !== 8 && (
                              <Button
                                type="button"
                                color="primary"
                                size="sm"
                                className="dynamic-field"
                                value={item.value}
                                onClick={addEditorStateHandler}
                                disabled={props.formModel.disabled}
                              >
                                {item.label}
                              </Button>
                            )
                        )}
                      </ButtonToolbar>
                    </div>
                  </>
                ) : props.formModel.communicationChannelId === 3 ? (
                  <>
                    <div className=" col-md-12 col-sm-12 col-12">
                      <div className="form__form-group mb-2">
                        <span className="form__form-group-label">
                          {t("alert_templates_viber")}
                        </span>
                        <span className="required-class"> *</span>
                        <div className="form__form-group-field">
                          <div className="form__form-group-input-wrap">
                            <Protect
                              itemType={SCREEN_ELEMENT_TYPES.FIELD}
                              itemName="field_alert_templates_body"
                            >
                              <TextEditor
                                onChange={onChange}
                                contentState={contentState}
                                maxChar={1000}
                                disabled={props.formModel.disabled}
                              />
                            </Protect>
                          </div>
                        </div>
                      </div>
                    </div>
                    <div className=" col-md-12 col-sm-12 col-12">
                      <ButtonToolbar>
                        {props.communicationChannelDynamicFields.map((item) => (
                          <Button
                            type="button"
                            color="primary"
                            size="sm"
                            className="dynamic-field"
                            value={item.value}
                            onClick={addEditorStateHandler}
                            disabled={props.formModel.disabled}
                          >
                            {item.label}
                          </Button>
                        ))}
                      </ButtonToolbar>
                    </div>
                  </>
                ) : (
                  ""
                )}
              </div>
            </TabPane>
            <hr />
            {spinner(ADD_ALERT_TEMPLATE) > -1 ? (
              <div className="text-center">
                <div className="spinner">
                  <LoadingIcon />
                </div>
              </div>
            ) : (
              <Protect
                itemType={SCREEN_ELEMENT_TYPES.BUTTON}
                itemName="btn_submit"
              >
                <Button
                  type="submit"
                  color="success"
                  form="alertTemplateForm"
                  className="submit-button"
                  disabled={props.formModel.disabled}
                  onClick={() => addInvalidationClass(selectedOrganization)}
                >
                  {props.formModel.id ? t("update") : t("submit")}
                </Button>
              </Protect>
            )}
          </TabContent>
        </Col>
      </Row>
    </Container>
  );
};

// Mapping the component's props to the reducer's state
const mapStateToProps = (state) => ({
  rtl: state.rtl.direction,
  formState: state.alertsSetup.formState,
  spinnerActions: state.system.spinnerActions,
  allCommunicationChannel: state.alertTemplates.allCommunicationChannel,
  communicationChannelDynamicFields:
    state.alertTemplates.communicationChannelDynamicFields,
});

// Mapping the component's props to the related actions
const mapDispatchToProps = (dispatch) => ({
  addAlertTemplateItem: (data) =>
    dispatch(alertsSetupActions.addAlertTemplateItem(data)),
});

// mapping actions via props
export default connect(mapStateToProps, mapDispatchToProps)(AlertTemplate);
