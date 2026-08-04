import React, { useState, useEffect } from "react";
import { connect } from "react-redux";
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
import { userGroupActions, systemActions } from "../../Redux/Actions";
import { userGroupConstants } from "../../Constants";
import { allSharedComponents } from "../../../../shared";
import { GENERIC_CRUD, SCREEN_ELEMENT_TYPES } from "../../../../system";
import UsersTab from "./Tabs/UsersTab";
import ServiceGroupsTab from "./Tabs/ServiceGroupsTab";

//You can extract any shared component needed from here.
const { Protect, CustomCheckbox, FormInputWrapper } = allSharedComponents;

const { COMPONENT_NAME } = userGroupConstants;
const { CREATE, UPDATE } = GENERIC_CRUD;

const UserGroupForm = (props) => {
  //Used for translation of key words.
  const { t } = useTranslation("common");

  const spinner = React.useCallback(
    (type) =>
      props.spinnerActions.findIndex((f) => f === COMPONENT_NAME + type),
    [props.spinnerActions]
  );

  const [activeTab, setActiveTab] = useState("generalTab");
  const toggle = (tab) => {
    if (activeTab !== tab) setActiveTab(tab);
  };

  useEffect(() => {
    if (props.model.id) {
      props.getAssociatedServiceGroups(props.model.id);
      props.getAssociatedUsers(props.model.id);
    }
    //eslint-disable-next-line
  }, []);

  const handleSubmit = (event, values) => {
    let ServiceGroups = [];
    let Users = [];
    if (props.users) {
      Users = props.users.map((user) => user.id);
    }
    if (props.serviceGroups) {
      ServiceGroups = props.serviceGroups.map(
        (serviceGroup) => serviceGroup.id
      );
    }
    const dataToSend = {
      servicePointGroupIds: ServiceGroups,
      userIds: Users,
      ...values,
    };
    // update case
    if (props.model.id) {
      props.updateItem(
        props.model.id,
        { ...props.model, ...dataToSend },
        props.gridState
      );
    } else {
      props.addItem({ ...dataToSend }, props.gridState);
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
                  toggle("generalTab");
                }}
              >
                {t("general")}
              </NavLink>
            </NavItem>
            <NavItem className="cursor_pointer">
              <NavLink
                className={classnames123({
                  active: activeTab === "usersTab",
                  //disabled: true
                })}
                onClick={() => {
                  toggle("usersTab");
                }}
              >
                {t("users")}
              </NavLink>
            </NavItem>
            <NavItem className="cursor_pointer">
              <NavLink
                className={classnames123({
                  active: activeTab === "serviceGroupsTab",
                  //disabled: true
                })}
                onClick={() => {
                  toggle("serviceGroupsTab");
                }}
              >
                {t("service_groups")}
              </NavLink>
            </NavItem>
          </Nav>

          <TabContent activeTab={activeTab}>
            <TabPane tabId="generalTab">
              <div className="form-height scrollable">
                <AvForm
                  id="userGroupForm"
                  className="form"
                  onValidSubmit={handleSubmit}
                >
                  <div className="row m-0">
                    <FormInputWrapper
                      isRequired
                      label="user_groups_name"
                      itemType={SCREEN_ELEMENT_TYPES.FIELD}
                      itemName="field_name"
                    >
                      <AvField
                        required
                        type="text"
                        maxLength="50"
                        name="name"
                        className="input-height"
                        value={props.model.name}
                        disabled={props.model.disabled}
                        errorMessage={t("configurational_data_field")}
                        validate={{
                          required: { value: true },
                          pattern: {
                            value: /^[^!@#$%^&*()_+\-=[\]{};':"\\|,.<>/?`~]+$/,
                          },
                        }}
                      />
                    </FormInputWrapper>
                    <FormInputWrapper
                      isRequired={true}
                      label="user_groups_description"
                      itemName="field_description"
                      itemType={SCREEN_ELEMENT_TYPES.FIELD}
                    >
                      <AvField
                        type="text"
                        name="description"
                        validate={{
                          required: {
                            value: true,
                            errorMessage: "Please enter a description",
                          },
                          maxLength: {
                            value: 500,
                            errorMessage:
                              "Your description must be between 1 and 500 characters",
                          },
                        }}
                        className="input-height"
                        value={props.model.description}
                        disabled={props.model.disabled}
                      />
                    </FormInputWrapper>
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
              </div>
            </TabPane>
            <TabPane tabId="usersTab">
              <div className="form-height scrollable">
                <UsersTab {...props} />
              </div>
            </TabPane>
            <TabPane tabId="serviceGroupsTab">
              <div className="form-height">
                <ServiceGroupsTab {...props} />
              </div>
            </TabPane>
            <hr />
            {spinner(CREATE + UPDATE) > -1 ? (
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
                  form="userGroupForm"
                  className="submit-button"
                  disabled={props.model.disabled}
                >
                  {props.model.id ? t("update") : t("submit")}
                </Button>
              </Protect>
            )}
          </TabContent>
        </Col>
      </Row>
    </Container>
  );
};

const mapStateToProps = (state) => ({
  spinnerActions: state.system.spinnerActions,
  selectedRows: state.system.selectedRows,
  everythingSelected: state.system.everythingSelected,
  users: state.userGroup.users,
  serviceGroups: state.userGroup.serviceGroups,
  userGroups: state.user.userGroups,
});

// Mapping the component's props to the related actions
const mapDispatchToProps = (dispatch) => ({
  addItem: (data, gridState) =>
    dispatch(userGroupActions.addItem(data, gridState)),
  updateItem: (id, data, gridState) =>
    dispatch(userGroupActions.updateItem(id, data, gridState)),
  selectedRowsFunction: (data) => dispatch(systemActions.selectedRows(data)),
  multipleUpdateItem: (data, gridState) =>
    dispatch(userGroupActions.multipleUpdateItem(data, gridState)),
  updateAllSelectedItems: (data, gridState) =>
    dispatch(userGroupActions.updateAllSelectedItems(data, gridState)),
  getAssociatedServiceGroups: (id) =>
    dispatch(userGroupActions.getAssociatedServiceGroups(id)),
  getAssociatedUsers: (id) => dispatch(userGroupActions.getAssociatedUsers(id)),
});

// mapping actions via props
export default connect(mapStateToProps, mapDispatchToProps)(UserGroupForm);
