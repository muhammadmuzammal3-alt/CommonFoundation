import React, { useState, useEffect } from "react";
import Select from "react-select";
import { connect } from "react-redux";
import { toast } from "react-toastify";
import classnames123 from "classnames";
import { useTranslation } from "react-i18next";
import LoadingIcon from "mdi-react/LoadingIcon";
import ChevronLeftIcon from "mdi-react/ChevronLeftIcon";
import ChevronRightIcon from "mdi-react/ChevronRightIcon";
import {
  Row,
  Col,
  Button,
  Nav,
  NavLink,
  NavItem,
  TabPane,
  Container,
  TabContent,
} from "reactstrap";
import {
  AvForm,
  AvField,
  AvCheckbox,
  AvCheckboxGroup,
  AvRadio,
  AvRadioGroup,
} from "availity-reactstrap-validation";
import { alertsSetupConstants } from "../../../../Constants";
import { alertsSetupActions } from "../../../../Redux/Actions";
import { customToast, allSharedComponents } from "../../../../../../shared";
import { GENERIC_CRUD, SCREEN_ELEMENT_TYPES } from "../../../../../../system";
import CommunicationChannelComponent from "../AlertTemplate/CommunicationChannelComponent";
import { CustomStyle } from "../../../../../../shared/components/Multi-Select-Custom-Style/CustomStyle";

//You can extract any shared component needed from here.
const { Protect, FormInputWrapper, CustomCheckbox } = allSharedComponents;

const { COMPONENT_NAME } = alertsSetupConstants;
const { CREATE, UPDATE } = GENERIC_CRUD;

const TABS = {
  DETAILS: 1,
  RECIPIENTS: 2,
  CONTENT: 3,
};

const ReminderForm = (props) => {
  //Used for translation of key words.
  const { t } = useTranslation("common");

  const spinner = React.useCallback(
    (type) =>
      props.spinnerActions.findIndex((f) => f === COMPONENT_NAME + type),
    [props.spinnerActions]
  );

  const [activeTab, setActiveTab] = useState(TABS.DETAILS);
  const nextStep = () => {
    setActiveTab(activeTab + TABS.DETAILS);
  };
  const previousStep = () => {
    setActiveTab(activeTab - TABS.DETAILS);
  };

  const [formName, setFormName] = useState("");
  const [notificationForm, setNotificationForm] = useState({});
  const [selectedUser, setSelectedUser] = useState(props.formModel.users);
  const [selectedRole, setSelectedRole] = useState(props.formModel.userRoles);
  const [enableReminder, setEnableReminder] = useState(
    props.formModel.enableReminder
  );
  const [selectedUserGroup, setSelectedUserGroup] = useState(
    props.formModel.userGroups
  );
  const [selectedContactType, setSelectedContactType] = useState(
    props.formModel.contactTypesIds
  );
  const [isValid, setIsValid] = useState(
    props.formModel.emails !== "" ? true : false
  );
  const [isChecked, setIsChecked] = useState(
    props.formModel.enableRecurrent ? false : true
  );

  const detailsHanldeSubmit = (event, values) => {
    let dataToSend = {
      ...values,
      enableReminder: enableReminder,
    };
    setNotificationForm({ ...notificationForm, ...dataToSend });
    nextStep();
  };

  const recipientsHanldeSubmit = (event, values) => {
    if (
      values.emails === "" &&
      (selectedUser === null || (selectedUser && selectedUser.length === 0)) &&
      (selectedRole === null || (selectedRole && selectedRole.length === 0)) &&
      (selectedUserGroup === null ||
        (selectedUserGroup && selectedUserGroup.length === 0)) &&
      selectedContactType.length === 0
    ) {
      customToast(t("please_select_atleast_one_field"), toast.TYPE.ERROR);
      return;
    }

    if (values.emails !== "" && !isValid) {
      return;
    }

    let userIds = [];
    let userRolesIds = [];
    let userGroupIds = [];

    if (selectedUser) {
      userIds = selectedUser.map((x) => x.id);
    }
    if (selectedRole) {
      userRolesIds = selectedRole.map((x) => x.id);
    }
    if (selectedUserGroup) {
      userGroupIds = selectedUserGroup.map((x) => x.id);
    }

    let dataToSend = {
      ...values,
      userIds: userIds,
      userRolesIds: userRolesIds,
      userGroupIds: userGroupIds,
    };
    setNotificationForm({ ...notificationForm, ...dataToSend });
    nextStep();
  };

  const handleSubmit = (event, values) => {
    let updatedData = [];
    setFormName("");

    if (
      props.formFieldList.some(
        (list) => list.isEnable && list.alertTemplate === null
      )
    ) {
      customToast(t("please_select_template"), toast.TYPE.ERROR);
      return;
    }

    // eslint-disable-next-line
    props.formFieldList.map((x) => {
      if (x.alertTemplate !== null) {
        updatedData.push(x);
      }
    });
    updatedData = updatedData.map((alert) => {
      return {
        alertTemplateId: alert.alertTemplate.id,
        isEnable: alert.isEnable,
      };
    });

    let dataToSend = {
      ...notificationForm,
      reminderAlertTemplate: [...updatedData],
      alertId: props.alertsSetupId,
    };
    // update case
    if (props.formModel.id) {
      props.updateReminder(props.formModel.id, {
        ...props.formModel,
        ...dataToSend,
      });
    } //add case
    else {
      props.addReminder({ ...dataToSend });
    }
  };

  const contactTypeHandler = (e) => {
    e.persist();
    const value = parseInt(e.target.value);
    // add to contact type list
    if (e.target.checked) {
      setSelectedContactType([...selectedContactType, value]);
    } else {
      // remove from contact type list
      setSelectedContactType(
        selectedContactType.filter((contactType) => contactType !== value)
      );
    }
  };

  const validate = (e) => {
    const newString = e.target.value;
    const allEmails =
      newString.split(";").length > 0 ? newString.split(";") : newString;
    for (let i = 0; i < newString.split(";").length; i++) {
      // eslint-disable-next-line
      if (!/^[\w-\.]+@([\w-]+\.)+[\w-]{2,4}$/.test(allEmails[i].trim())) {
        document.getElementById("reminderEmail").classList.add("border-danger");
        setIsValid(false);
      } else {
        document
          .getElementById("reminderEmail")
          .classList.remove("border-danger");
        setIsValid(true);
      }
    }
    if (newString === "") {
      document
        .getElementById("reminderEmail")
        .classList.remove("border-danger");
    }
  };

  useEffect(() => {
    if (
      props.formFieldList.length > 1 &&
      props.formModel.reminderAlertTemplate.length > 0
    ) {
      const list = [...props.formFieldList];
      props.formModel.reminderAlertTemplate.forEach((x) => {
        if (x.alertTemplate) {
          const itemIndex = list.findIndex(
            (f) =>
              f.communicationChannelId ===
              x.alertTemplate.communicationChannelId
          );
          if (itemIndex !== -1) {
            list[itemIndex].communicationChannelId =
              x.alertTemplate.communicationChannelId;
            list[itemIndex].alertTemplateId = x.alertTemplateId;
            list[itemIndex].alertTemplate = x.alertTemplate;
            list[itemIndex].isEnable = x.isEnable;
          }
        }
      });

      if (props.formFieldList.length > 1 && props.allTemplates.length > 0) {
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

      props.setFormFieldList(list);
    }
    // eslint-disable-next-line
  }, [props.formModel]);

  return (
    <Container>
      <Row>
        <Col>
          <Nav tabs className="mb-2">
            <NavItem className="cursor_pointer">
              <NavLink
                className={classnames123({
                  active: activeTab === TABS.DETAILS,
                })}
              >
                {t("alerts_setup_reminder_details")}
              </NavLink>
            </NavItem>
            <NavItem className="cursor_pointer">
              <NavLink
                className={classnames123({
                  active: activeTab === TABS.RECIPIENTS,
                })}
              >
                {t("alerts_setup_reminder_recipients")}
              </NavLink>
            </NavItem>
            <NavItem className="cursor_pointer">
              <NavLink
                className={classnames123({
                  active: activeTab === TABS.CONTENT,
                })}
              >
                {t("alerts_setup_reminder_content")}
              </NavLink>
            </NavItem>
          </Nav>
          <TabContent activeTab={activeTab}>
            <TabPane tabId={TABS.DETAILS}>
              <AvForm
                id="detailsForm"
                className="form"
                onValidSubmit={detailsHanldeSubmit}
              >
                <div className="row m-0 form-height scrollable">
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
                      value={props.formModel.description}
                    />
                  </FormInputWrapper>
                  <FormInputWrapper label="">
                    <label
                      className="toggle-btn ml-0 pt-3 pb-3"
                      htmlFor="enableReminder_toggle"
                    >
                      <span className="toggle__label mr-0">
                        {t("alerts_setup_enable_reminder")}
                      </span>
                      <input
                        className="toggle-btn__input"
                        type="checkbox"
                        name="enableReminder_toggle"
                        id="enableReminder_toggle"
                        checked={enableReminder}
                        onChange={() => setEnableReminder(!enableReminder)}
                      />
                      <span className="toggle-btn__input-label switch__button ml-3 mr-3" />
                    </label>
                  </FormInputWrapper>
                  <div className="col-12">
                    <div className="form__form-group">
                      <div className="form__form-group-field">
                        <div className="form__form-group-input-wrap">
                          <div className="d-flex align-items-baseline">
                            {t("alerts_setup_sent_reminder")}
                            <span className="mr-2 ml-2">
                              <AvField
                                required
                                type="number"
                                min="1"
                                max="1440"
                                name="reminderAfterTrigger"
                                value={props.formModel.reminderAfterTrigger}
                                style={{ height: "27px" }}
                              />
                            </span>
                            {t("sent_reminder_minutes")}
                          </div>
                        </div>
                      </div>
                    </div>
                  </div>
                  <div className="col-12">
                    <div className="form__form-group">
                      <div className="form__form-group-field">
                        <div className="form__form-group-input-wrap">
                          <CustomCheckbox
                            id="enableRecurrent"
                            name="enableRecurrent"
                            value={props.formModel.enableRecurrent}
                            className="custom-control custom-checkbox z-index"
                            onClick={(e) =>
                              setIsChecked(e.target.checked ? false : true)
                            }
                          >
                            <div className="d-flex align-items-baseline">
                              {t("alert_setup_recurrent_every")}
                              <span className="mr-2 ml-2">
                                <AvField
                                  required={!isChecked}
                                  type="number"
                                  min="1"
                                  max="1440"
                                  name="recurrentTime"
                                  value={props.formModel.recurrentTime}
                                  style={{ height: "27px" }}
                                  disabled={isChecked}
                                />
                              </span>
                              {t("recurrent_minutes")}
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
                            value={props.formModel.alertWorkingScheduleId}
                          >
                            <AvRadio
                              className="radio-button"
                              label={t("alert_setup_location_ws")}
                              value={1}
                            />
                            <AvRadio
                              className="radio-button"
                              label={t("alert_setup_sp_ws")}
                              value={2}
                            />
                            <AvRadio
                              className="radio-button"
                              label={t("alert_setup_24_7")}
                              value={3}
                            />
                          </AvRadioGroup>
                        </div>
                      </div>
                    </div>
                  </div>
                </div>
              </AvForm>
              <hr />
              <Button
                type="submit"
                color="success"
                form="detailsForm"
                className={`icon icon--right btn btn-next btn-success btn-sm ${
                  props.rtl === "rtl" ? "pull-left" : "pull-right"
                } `}
              >
                <p>
                  {t("next")} <ChevronRightIcon />
                </p>
              </Button>
            </TabPane>
            <TabPane tabId={TABS.RECIPIENTS}>
              <AvForm
                id="recipientsForm"
                className="form"
                onValidSubmit={recipientsHanldeSubmit}
              >
                <div className="row m-0 form-height scrollable">
                  <FormInputWrapper
                    label="user"
                    itemType={SCREEN_ELEMENT_TYPES.FIELD}
                    itemName="field_user"
                  >
                    <Select
                      isMulti
                      styles={CustomStyle}
                      name="userId"
                      options={props.allUsers}
                      value={selectedUser}
                      onChange={(e) => setSelectedUser(e)}
                      maxMenuHeight={200}
                      getOptionLabel={(x) => t(x.userName)}
                      getOptionValue={(x) => x.id}
                      className="z-index3"
                      classNamePrefix=""
                    />
                  </FormInputWrapper>
                  <FormInputWrapper
                    label="user_groups"
                    itemType={SCREEN_ELEMENT_TYPES.FIELD}
                    itemName="field_user_groups"
                  >
                    <Select
                      isMulti
                      styles={CustomStyle}
                      name="user_groupsId"
                      options={props.allUserGroups}
                      value={selectedUserGroup}
                      onChange={(e) => setSelectedUserGroup(e)}
                      maxMenuHeight={200}
                      getOptionLabel={(x) => t(x.name)}
                      getOptionValue={(x) => x.id}
                      className="z-index2"
                      classNamePrefix=""
                    />
                  </FormInputWrapper>
                  <FormInputWrapper
                    label="roles"
                    itemType={SCREEN_ELEMENT_TYPES.FIELD}
                    itemName="field_roles"
                  >
                    <Select
                      isMulti
                      styles={CustomStyle}
                      name="rolesId"
                      options={props.allRoles}
                      value={selectedRole}
                      onChange={(e) => setSelectedRole(e)}
                      maxMenuHeight={200}
                      getOptionLabel={(x) => t(x.roleDescription)}
                      getOptionValue={(x) => x.id}
                      className="z-index1"
                      classNamePrefix=""
                    />
                  </FormInputWrapper>
                  <FormInputWrapper
                    label="alerts_setup_specific_emails"
                    itemName="field_alerts_setup_specific_emails"
                    itemType={SCREEN_ELEMENT_TYPES.FIELD}
                  >
                    <AvField
                      id="reminderEmail"
                      type="text"
                      name="emails"
                      className="input-height"
                      onChange={(e) => validate(e)}
                      value={props.formModel.emails}
                      placeholder="abc@gmail.com;x@unixfor.gr"
                    />
                  </FormInputWrapper>
                  <div className=" col-md-12 col-sm-12 col-12">
                    <div className="form__form-group">
                      <span className="form__form-group-label">
                        {t("contacts_contact_type")}
                      </span>
                      <div className="form__form-group-field">
                        <div className="form__form-group-input-wrap">
                          <Protect
                            itemType={SCREEN_ELEMENT_TYPES.FIELD}
                            itemName="field_contact_type"
                          >
                            <AvCheckboxGroup
                              inline
                              name="contactTypesIds"
                              className="custom_checkbox"
                              value={selectedContactType}
                            >
                              {props.allContactTypes.map((type, i) => (
                                <AvCheckbox
                                  customInput
                                  label={type.name}
                                  value={type.id}
                                  className="chkbox__rtl checkbox-width"
                                  onClick={contactTypeHandler}
                                  id={`reminderCheckBox-${i}`}
                                  key={`reminderCheckBox-${i}`}
                                />
                              ))}
                            </AvCheckboxGroup>
                          </Protect>
                        </div>
                      </div>
                    </div>
                  </div>
                </div>
              </AvForm>
              <hr />
              <div className="tabs_spinner">
                <Button
                  type="button"
                  color="success"
                  className="icon btn btn-prev btn-success btn-sm pull-left"
                  onClick={previousStep}
                >
                  <p>
                    <ChevronLeftIcon /> {t("previous")}
                  </p>
                </Button>
                <Button
                  type="submit"
                  color="success"
                  form="recipientsForm"
                  className="icon icon--right btn btn-next btn-success btn-sm pull-right"
                >
                  <p>
                    {t("next")} <ChevronRightIcon />
                  </p>
                </Button>
              </div>
            </TabPane>
            <TabPane tabId={TABS.CONTENT}>
              <AvForm
                id="reminderForm"
                className="form"
                onValidSubmit={(event, values) => {
                  if (formName === "reminderForm") handleSubmit(event, values);
                }}
              >
                <div className="row m-0 form-height scrollable">
                  <CommunicationChannelComponent
                    {...props}
                    name="reminder"
                    setFormName={setFormName}
                    formFieldList={props.formFieldList}
                    setFormFieldList={props.setFormFieldList}
                  />
                </div>
              </AvForm>
              <hr />
              <div className="tabs_spinner">
                <Button
                  type="button"
                  color="success"
                  className="icon btn btn-prev btn-success btn-sm pull-left"
                  onClick={previousStep}
                >
                  <p>
                    <ChevronLeftIcon /> {t("previous")}
                  </p>
                </Button>
                {spinner(CREATE + UPDATE) > -1 ? (
                  <div className="text-center mr-3">
                    <div className="spinner">
                      <LoadingIcon />
                    </div>
                  </div>
                ) : (
                  <Button
                    type="submit"
                    color="success"
                    form="reminderForm"
                    className="btn btn-submit btn-success btn-sm pull-right"
                    disabled={props.model.disabled}
                    onClick={() => setFormName("reminderForm")}
                  >
                    {props.formModel.id ? t("update") : t("submit")}
                  </Button>
                )}
              </div>
            </TabPane>
          </TabContent>
        </Col>
      </Row>
    </Container>
  );
};

const mapStateToProps = (state) => ({
  rtl: state.rtl,
  spinnerActions: state.system.spinnerActions,
  allUsers: state.user.allUsers,
  allRoles: state.role.allRoles,
  allUserGroups: state.userGroup.allUserGroups,
  allContactTypes: state.contacts.allContactTypes,
  alertsSetupId: state.alertsSetup.alertsSetupId,
  allTemplates: state.alertsSetup.allTemplates,
});

// Mapping the component's props to the related actions
const mapDispatchToProps = (dispatch) => ({
  addReminder: (data) => dispatch(alertsSetupActions.addReminder(data)),
  updateReminder: (id, data) =>
    dispatch(alertsSetupActions.updateReminder(id, data)),
});

// mapping actions via props
export default connect(mapStateToProps, mapDispatchToProps)(ReminderForm);
