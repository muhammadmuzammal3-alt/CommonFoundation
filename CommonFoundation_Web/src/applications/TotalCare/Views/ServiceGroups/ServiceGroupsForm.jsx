import React, { useState, useEffect } from "react";
import { connect } from "react-redux";
import classnames123 from "classnames";
import { useTranslation } from "react-i18next";
import LoadingIcon from "mdi-react/LoadingIcon";
import {
  Row,
  Container,
  Col,
  TabContent,
  TabPane,
  Nav,
  NavItem,
  NavLink,
  Button,
} from "reactstrap";
import { AvForm, AvField } from "availity-reactstrap-validation";
import { tcServiceGroupsActions } from "../../Redux/Actions";
import { tcServiceGroupsConstants } from "../../Constants";
import { allSharedComponents } from "../../../../shared";
import { GENERIC_CRUD, SCREEN_ELEMENT_TYPES } from "../../../../system";
import UserGroupsTab from "./Tabs/UserGroupsTab";
import ServicePointsTab from "./Tabs/ServicePointsTab";
import DowntimeCategoriesListTab from "./Tabs/DowntimeCategoriesListTab";

//You can extract any shared component needed from here.
const { Protect, CustomCheckbox, FormInputWrapper } = allSharedComponents;

const { COMPONENT_NAME } = tcServiceGroupsConstants;
const { CREATE, UPDATE } = GENERIC_CRUD;

const ServiceGroupsForm = (props) => {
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

  const [selectedDowntimeCategory, setSelectedDowntimeCategory] =
    useState(null);

  const handleSubmit = (event, values) => {
    let servicePointsIds = [];
    [...props.servicePoints].forEach((servicePoint) => {
      servicePointsIds = [...servicePointsIds, servicePoint.id];
    });
    let userGroups = [];
    if (props.userGroups) {
      userGroups = props.userGroups.map((userGroup) => userGroup.id);
    }

    const object = {
      ...props.model,
      ...values,
      servicePointIds: servicePointsIds,
      userGroupIds: userGroups,
    };
    // update case
    if (props.model.id) {
      props.updateItem(props.model.id, { ...object }, props.gridState);
    } else {
      props.addItem({ ...object }, props.gridState);
    }
  };
  useEffect(() => {
    if (props.model.id) {
      props.getServicePoints(props.model.id);
      props.getAssociatedUserGroups(props.model.id);
    }
    //eslint-disable-next-line
  }, []);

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
                  active: activeTab === "servicePointsTab",
                })}
                onClick={() => {
                  toggle("servicePointsTab");
                }}
              >
                {t("service_points")}
              </NavLink>
            </NavItem>
            <NavItem className="cursor_pointer">
              <NavLink
                className={classnames123({
                  active: activeTab === "userGroupTab",
                })}
                onClick={() => {
                  toggle("userGroupTab");
                }}
              >
                {t("user_groups")}
              </NavLink>
            </NavItem>
            <NavItem className="cursor_pointer">
              <NavLink
                className={classnames123({
                  active: activeTab === "downtimeCategoriesListTab",
                })}
                onClick={() => {
                  toggle("downtimeCategoriesListTab");
                }}
              >
                {t("downtime_categories_list")}
              </NavLink>
            </NavItem>
          </Nav>
          <TabContent activeTab={activeTab}>
            <TabPane tabId="generalTab" className="form-height">
              <AvForm
                id="serviceGroupForm"
                className="form"
                onValidSubmit={handleSubmit}
              >
                <div className="outer-div row ">
                  <FormInputWrapper
                    isRequired
                    label="service_point_groups_name"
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
                    />
                  </FormInputWrapper>
                  <FormInputWrapper
                    isRequired
                    label="service_point_groups_code"
                    itemType={SCREEN_ELEMENT_TYPES.FIELD}
                    itemName="field_code"
                  >
                    <AvField
                      required
                      type="text"
                      maxLength="50"
                      name="code"
                      className="input-height"
                      value={props.model.code}
                      disabled={props.model.disabled}
                    />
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
            </TabPane>
            <TabPane tabId="userGroupTab">
              <div className="form-height scrollable">
                <UserGroupsTab {...props} />
              </div>
            </TabPane>
            <TabPane tabId="servicePointsTab">
              <div className="form-height scrollable">
                <ServicePointsTab {...props} />
              </div>
            </TabPane>
            <TabPane tabId="downtimeCategoriesListTab">
              <div className="form-height">
                <DowntimeCategoriesListTab
                  {...props}
                  selectedDowntimeCategory={selectedDowntimeCategory}
                  setSelectedDowntimeCategory={setSelectedDowntimeCategory}
                />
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
                  form="serviceGroupForm"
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
  servicePoints: state.tcServiceGroups.servicePoints,
  userGroups: state.tcServiceGroups.userGroups,
});

// Mapping the component's props to the related actions
const mapDispatchToProps = (dispatch) => ({
  addItem: (data, gridState) =>
    dispatch(tcServiceGroupsActions.addItem(data, gridState)),
  updateItem: (id, data, gridState) =>
    dispatch(tcServiceGroupsActions.updateItem(id, data, gridState)),
  getServicePoints: (id) =>
    dispatch(tcServiceGroupsActions.getServicePoints(id)),
  getAssociatedUserGroups: (id) =>
    dispatch(tcServiceGroupsActions.getAssociatedUserGroups(id)),
});

// mapping actions via props
export default connect(mapStateToProps, mapDispatchToProps)(ServiceGroupsForm);
