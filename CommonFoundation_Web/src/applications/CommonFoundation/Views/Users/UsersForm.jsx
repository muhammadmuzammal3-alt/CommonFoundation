import React, { useState, useEffect } from "react";
import Select from "react-select";
import { connect } from "react-redux";
import { toast } from "react-toastify";
import classnames123 from "classnames";
import { useTranslation } from "react-i18next";
import LoadingIcon from "mdi-react/LoadingIcon";
import {
  Row,
  Container,
  Col,
  Button,
  TabContent,
  TabPane,
  Nav,
  NavItem,
  NavLink,
} from "reactstrap";
import { AvForm, AvField } from "availity-reactstrap-validation";
import { userActions, systemActions } from "../../Redux/Actions";
import { loginActions } from "../../../../redux/actions";
import { userConstants } from "../../Constants";
import { allSharedComponents, customToast } from "../../../../shared";
import { GENERIC_CRUD, SCREEN_ELEMENT_TYPES } from "../../../../system";
import RoleTab from "./Tabs/RolesTab";
import UserGroupTab from "./Tabs/UserGroupsTab";
import {
  addInvalidationClass,
  checkOnBlurValidation,
} from "../../../../shared";

//You can extract any shared component needed from here.
const { Protect, CustomCheckbox, FormInputWrapper, AlertModal } =
  allSharedComponents;

const { COMPONENT_NAME } = userConstants;
const { CREATE, UPDATE } = GENERIC_CRUD;

const UserForm = (props) => {
  //Used for translation of key words.
  const { t } = useTranslation("common");

  const spinner = React.useCallback(
    (type) =>
      props.spinnerActions.findIndex((f) => f === COMPONENT_NAME + type),
    [props.spinnerActions]
  );

  const [selectedUserType, setSelectedUserType] = useState(
    props.model.userType
  );
  const [selectedOrganization, setSelectedOrganization] = useState(
    props.model.organization
  );

  const [alertModal, setAlertModal] = useState(false);
  const toggleModal = () => {
    setAlertModal((prevState) => !prevState);
  };

  const [activeTab, setActiveTab] = useState("generalTab");
  const toggleTab = (tab) => {
    if (activeTab !== tab) setActiveTab(tab);
  };

  useEffect(() => {
    if (!props.everythingSelected && props.selectedRows.length)
      props.setselectedRoles(props.userRoles);
    //eslint-disable-next-line
  }, [props.userRoles]);

  useEffect(() => {
    if (props.model.id) {
      props.getAssociatedUserGroups(props.model.id);
    }
    //eslint-disable-next-line
  }, []);

  const sendEmailHandler = () => {
    props.reSendEmailVerification(props.model.id);
    toggleModal();
  };

  const handleSubmit = (event, values) => {
    if (selectedUserType === null && !props.isMultiEditEnabled) {
      return;
    }
    if (selectedOrganization === null && !props.isMultiEditEnabled) {
      return;
    }
    if (selectedUserType === undefined && selectedOrganization === undefined) {
      customToast(t("please_select_atleast_one_field"), toast.TYPE.ERROR);
      return;
    }
    let userRoles = [];
    let userGroups = [];
    if (props.userGroups) {
      userGroups = props.userGroups.map((userGroup) => userGroup.id);
    }
    if (props.selectedRoles) {
      userRoles = props.selectedRoles.map((role) => role.id);
    }

    const dataToSend = {
      roleIds: userRoles,
      userGroupIds: userGroups,
      userTypeId: selectedUserType ? selectedUserType.id : null,
      organizationId: selectedOrganization ? selectedOrganization.id : null,
      ...values,
    };

    if (!props.isMultiEditEnabled && !props.model.id) {
      props.addItem({ ...dataToSend }, props.gridState);
    } else if (props.model.id) {
      props.updateItem(
        props.model.id,
        { id: props.model.id, ...props.model, ...dataToSend },
        props.gridState
      );
    } else {
      // multiple update
      let selectedRowsIds = [];
      props.selectedRows.forEach((row) => {
        selectedRowsIds = [...selectedRowsIds, row.id];
      });

      // bulk update case
      if (props.everythingSelected) {
        const data = {
          userTypeId: selectedUserType ? selectedUserType.id : null,
          organizationId: selectedOrganization ? selectedOrganization.id : null,
        };
        props.updateAllSelectedItems(data, props.gridState);
      } else {
        const object = {
          userIds: [...selectedRowsIds],
          userTypeId: selectedUserType ? selectedUserType.id : null,
          organizationId: selectedOrganization ? selectedOrganization.id : null,
        };

        props.selectedRowsFunction([]);
        props.multipleUpdateItem(object, props.gridState);
      }
    }
  };

  return (
    <Container>
      <Row>
        <Col>
          <Nav tabs className="mb-2">
            <NavItem className="cursor_pointer">
              <NavLink
                className={classnames123({
                  active: activeTab === "generalTab",
                })}
                onClick={() => {
                  toggleTab("generalTab");
                }}
              >
                {t("general")}
              </NavLink>
            </NavItem>
            <NavItem className="cursor_pointer">
              <NavLink
                className={classnames123({
                  active: activeTab === "userGroupTab",
                })}
                onClick={() => {
                  toggleTab("userGroupTab");
                }}
              >
                {t("user_groups")}
              </NavLink>
            </NavItem>
            <NavItem className="cursor_pointer">
              <NavLink
                className={classnames123({
                  active: activeTab === "roleTab",
                })}
                onClick={() => {
                  toggleTab("roleTab");
                }}
              >
                {t("roles")}
              </NavLink>
            </NavItem>
          </Nav>
          <TabContent activeTab={activeTab}>
            <TabPane tabId="generalTab">
              <div className="form-height scrollable">
                <AvForm
                  id="UserForm"
                  className="form"
                  onValidSubmit={handleSubmit}
                >
                  <div className="row m-0">
                    {!props.isMultiEditEnabled ? (
                      <>
                        <FormInputWrapper
                          isRequired
                          label="users_user_name"
                          itemName="field_userName"
                          itemType={SCREEN_ELEMENT_TYPES.FIELD}
                        >
                          <AvField
                            required
                            type="text"
                            maxLength="50"
                            name="userName"
                            className="input-height"
                            value={props.model.userName}
                            disabled={props.model.disabled}
                          />
                        </FormInputWrapper>
                        <FormInputWrapper
                          isRequired
                          label="users_email"
                          itemName="field_email"
                          itemType={SCREEN_ELEMENT_TYPES.FIELD}
                        >
                          <AvField
                            required
                            type="email"
                            name="email"
                            className="input-height"
                            value={props.model.email}
                            disabled={props.model.disabled}
                          />
                        </FormInputWrapper>
                      </>
                    ) : (
                      ""
                    )}
                    <FormInputWrapper
                      isRequired={!props.isMultiEditEnabled}
                      label="user_types"
                      itemName="field_userTypeId"
                      itemType={SCREEN_ELEMENT_TYPES.FIELD}
                    >
                      <Select
                        name="userTypeId"
                        options={props.userTypes.allUserTypes}
                        value={selectedUserType}
                        onBlur={(e) =>
                          checkOnBlurValidation(e, selectedUserType, 0)
                        }
                        onChange={setSelectedUserType}
                        maxMenuHeight={200}
                        getOptionLabel={(x) => x.name}
                        getOptionValue={(x) => x.id}
                        className="react-select"
                        placeholder={t("select")}
                        isDisabled={props.model.disabled}
                        classNamePrefix="react-select"
                      />
                    </FormInputWrapper>
                    <FormInputWrapper
                      isRequired={!props.isMultiEditEnabled}
                      label="organizations"
                      itemName="field_organizationId"
                      itemType={SCREEN_ELEMENT_TYPES.FIELD}
                    >
                      <Select
                        name="organizationId"
                        options={props.organizations.allOrganizations}
                        value={selectedOrganization}
                        onBlur={(e) =>
                          checkOnBlurValidation(e, selectedOrganization, 1)
                        }
                        onChange={setSelectedOrganization}
                        maxMenuHeight={200}
                        getOptionLabel={(x) => x.name}
                        getOptionValue={(x) => x.id}
                        className="react-select"
                        placeholder={t("select")}
                        isDisabled={props.model.disabled}
                        classNamePrefix="react-select"
                      />
                    </FormInputWrapper>
                    {!props.isMultiEditEnabled ? (
                      <FormInputWrapper
                        label="users_telephone"
                        itemType={SCREEN_ELEMENT_TYPES.FIELD}
                        itemName="field_users_telephone"
                      >
                        <AvField
                          type="text"
                          maxLength="50"
                          name="telephone"
                          className="input-height"
                          value={props.model.telephone}
                          disabled={props.model.disabled}
                        />
                      </FormInputWrapper>
                    ) : (
                      ""
                    )}
                    {!props.model.isActive && !props.isMultiEditEnabled ? (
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
              </div>
            </TabPane>
            <TabPane tabId="userGroupTab">
              <div className="form-height scrollable">
                <UserGroupTab {...props} />
              </div>
            </TabPane>
            <TabPane tabId="roleTab">
              <div className="form-height">
                <RoleTab {...props} />
              </div>
            </TabPane>
            <hr />
            <div className="d-flex">
              {props.model.id ? (
                <Protect
                  itemType={SCREEN_ELEMENT_TYPES.BUTTON}
                  itemName="btn_resend_email"
                >
                  <Button
                    type="button"
                    className="submit-button"
                    color="success"
                    onClick={toggleModal}
                    disabled={props.model.disabled}
                  >
                    {t("reset_password")}
                  </Button>
                </Protect>
              ) : (
                ""
              )}

              {spinner(CREATE + UPDATE) > -1 ? (
                <div className="text-center submit-button">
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
                    form="UserForm"
                    className="submit-button"
                    disabled={props.model.disabled}
                    onClick={() =>
                      addInvalidationClass(
                        selectedUserType,
                        selectedOrganization
                      )
                    }
                  >
                    {props.model.id ? t("update") : t("submit")}
                  </Button>
                </Protect>
              )}
            </div>
          </TabContent>
        </Col>
      </Row>
      <AlertModal
        modal={alertModal}
        toggle={toggleModal}
        function={sendEmailHandler}
        message={t("email_msg")}
      />
    </Container>
  );
};

const mapStateToProps = (state) => {
  return {
    spinnerActions: state.system.spinnerActions,
    organizations: state.organization,
    userTypes: state.userTypes,
    selectedRows: state.system.selectedRows,
    everythingSelected: state.system.everythingSelected,
    userRoles: state.user.roles,
    userGroups: state.user.userGroups,
  };
};

// Mapping the component's props to the related actions
const mapDispatchToProps = (dispatch) => ({
  addItem: (data, gridState) => dispatch(userActions.addItem(data, gridState)),
  updateItem: (id, data, gridState) =>
    dispatch(userActions.updateItem(id, data, gridState)),
  selectedRowsFunction: (data) => dispatch(systemActions.selectedRows(data)),
  multipleUpdateItem: (data, gridState) =>
    dispatch(userActions.multipleUpdateItem(data, gridState)),
  updateAllSelectedItems: (data, gridState) =>
    dispatch(userActions.updateAllSelectedItems(data, gridState)),
  getAssociatedUserGroups: (id) =>
    dispatch(userActions.getAssociatedUserGroups(id)),
  reSendEmailVerification: (id) =>
    dispatch(loginActions.reSendEmailVerification(id)),
});

// mapping actions via props
export default connect(mapStateToProps, mapDispatchToProps)(UserForm);
