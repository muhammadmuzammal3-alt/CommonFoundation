import React, { useState, useEffect } from "react";
import Select from "react-select";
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
  Label,
} from "reactstrap";
import {
  AvForm,
  AvField,
  AvCheckboxGroup,
  AvCheckbox,
} from "availity-reactstrap-validation";
import AvGroup from "availity-reactstrap-validation/lib/AvGroup";
import { roleActions, systemActions } from "../../Redux/Actions";
import { roleConstants } from "../../Constants";
import {
  allSharedComponents,
  addInvalidationClass,
  checkOnBlurValidation,
} from "../../../../shared";
import {
  SCREEN_PRIVILIDGES,
  GENERIC_CRUD,
  SCREEN_ELEMENT_TYPES,
  APPLICATION,
} from "../../../../system";
import PrivilegesComponent from "./Tabs/privilegesComponent";

//You can extract any shared component needed from here.
const { Protect, FormInputWrapper, CustomCheckbox } = allSharedComponents;

const { COMPONENT_NAME } = roleConstants;
const { CREATE, UPDATE } = GENERIC_CRUD;

const RoleForm = (props) => {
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

  const [formFieldList, setFormFieldList] = useState([
    {
      id: 0,
      screenId: 0,
      screenName: "",
      privilige: SCREEN_PRIVILIDGES.NONE,
      applicationId: null,
      checkedStatus: false,
    },
  ]);

  const [selectedApplication, setSelectedApplication] = useState(
    props.model.defaultApplication
  );

  const [application, setApplication] = useState(
    props.model.allowedApplications ? [...props.model.allowedApplications] : []
  );

  const applicationHandler = (e) => {
    e.persist();
    const value = parseInt(e.target.value);

    // add to application list
    if (e.target.checked) {
      setApplication([
        ...application,
        {
          id: value,
          name:
            value === APPLICATION.COMMON_FOUNDATION
              ? t("common_foundation")
              : value === APPLICATION.TOTAL_CARE
              ? t("total_care")
              : value === APPLICATION.TRANSACTION_SERVER
              ? t("transaction_server")
              : value === APPLICATION.REPORTS_MANAGER
              ? t("reports_manager")
              : "",
        },
      ]);
    } else {
      // remove from application list
      setApplication(
        application.filter((application) => application.id !== value)
      );
    }
  };

  // function to handle form submission
  const handleSubmit = (event, values) => {
    if (selectedApplication === null) {
      return;
    }

    const privilegesToSend = [];
    formFieldList.forEach((x) => {
      const obj = {};
      obj.screenPriviliges = +(x.privilige || SCREEN_PRIVILIDGES.NONE);
      obj.roleId = props.roleId;
      obj.screenId = +(x.screenId || 0);
      privilegesToSend.push(obj);
    });

    const dataToSend = {
      ...values,
      defaultApplicationId: selectedApplication.id,
      privileges: privilegesToSend,
    };

    //update case
    if (props.roleId) {
      props.updateItem(
        props.roleId,
        { ...props.model, ...dataToSend, id: props.roleId },
        props.gridState
      );
    } else {
      props.addItem({ ...dataToSend }, props.gridState);
    }
    props.isModalFormVisible(true);
  };

  useEffect(() => {
    if (formFieldList.length === 1 && props.allScreens) {
      const viewElements = [];
      props.allScreens.forEach((s) => {
        s.screens.forEach((g) => {
          viewElements.push({
            id: 0,
            screenId: g.id,
            screenName: g.screenName,
            applicationId: g.application.id,
            privilige: SCREEN_PRIVILIDGES.NONE,
          });
        });
      });

      setFormFieldList(viewElements);
    }
    if (formFieldList.length > 1 && props.roleScreens.length > 0) {
      const list = [...formFieldList];
      props.roleScreens.forEach((r) => {
        const itemIndex = list.findIndex((f) => f.screenId === r.screenId);

        if (itemIndex !== -1) {
          list[itemIndex].privilige =
            r.screenPriviliges || SCREEN_PRIVILIDGES.NONE;
          list[itemIndex].applicationId = r.application.id;
        }
      });

      setFormFieldList(list);
    }
    //eslint-disable-next-line
  }, [props.allScreens, props.roleScreens]);

  //for default application value set to null
  useEffect(() => {
    if (selectedApplication && selectedApplication.id) {
      if (!application.find((x) => x.id === selectedApplication.id)) {
        setSelectedApplication(null);
      }
    }
    //eslint-disable-next-line
  }, [application]);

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
                  active: activeTab === "foundationPrivilegeTab",

                  disabled:
                    !props.roleId ||
                    !application.some(
                      (x) => x.id === APPLICATION.COMMON_FOUNDATION
                    ),
                })}
                onClick={() => {
                  toggle("foundationPrivilegeTab");
                }}
              >
                {t("common_foundation")}
              </NavLink>
            </NavItem>
            <NavItem className="cursor_pointer">
              <NavLink
                className={classnames123({
                  active: activeTab === "totalCarePrivilegeTab",

                  disabled:
                    !props.roleId ||
                    !application.some((x) => x.id === APPLICATION.TOTAL_CARE),
                })}
                onClick={() => {
                  toggle("totalCarePrivilegeTab");
                }}
              >
                {t("total_care")}
              </NavLink>
            </NavItem>
            <NavItem className="cursor_pointer">
              <NavLink
                className={classnames123({
                  active: activeTab === "transactionServerPrivilegeTab",

                  disabled:
                    !props.roleId ||
                    !application.some(
                      (x) => x.id === APPLICATION.TRANSACTION_SERVER
                    ),
                })}
                onClick={() => {
                  toggle("transactionServerPrivilegeTab");
                }}
              >
                {t("transaction_server")}
              </NavLink>
            </NavItem>
          </Nav>
          <TabContent activeTab={activeTab}>
            <TabPane
              tabId="generalTab"
              className="form-height overflow-y hide-x"
            >
              <AvForm
                id="RolesForm"
                className="form"
                onValidSubmit={handleSubmit}
              >
                <div className="outer-div row ">
                  <FormInputWrapper
                    isRequired
                    label="role_description"
                    itemType={SCREEN_ELEMENT_TYPES.FIELD}
                    itemName="field_roleDescription"
                  >
                    <AvField
                      required
                      type="text"
                      maxLength="50"
                      name="roleDescription"
                      className="input-height"
                      value={props.model.roleDescription}
                      disabled={props.model.disabled}
                    />
                  </FormInputWrapper>

                  <FormInputWrapper
                    isRequired
                    label="role_default_application"
                    itemName="field_defaultApplicationId"
                    itemType={SCREEN_ELEMENT_TYPES.FIELD}
                  >
                    <Select
                      name="defaultApplicationId"
                      options={application}
                      value={selectedApplication}
                      onChange={setSelectedApplication}
                      onBlur={(e) =>
                        checkOnBlurValidation(e, selectedApplication, 0)
                      }
                      maxMenuHeight={200}
                      getOptionLabel={(x) => t(x.name)}
                      getOptionValue={(x) => x.id}
                      className="react-select"
                      placeholder={t("select")}
                      isDisabled={
                        props.model.disabled || application.length === 0
                      }
                      classNamePrefix="react-select"
                    />
                  </FormInputWrapper>
                  <FormInputWrapper
                    isRequired
                    label="role_applications"
                    itemType={SCREEN_ELEMENT_TYPES.FIELD}
                    itemName="field_applications"
                  >
                    <AvCheckboxGroup
                      name="allowedApplicationIds"
                      className="custom_checkbox"
                      value={props.model.allowedApplicationIds}
                      required
                    >
                      <AvCheckbox
                        customInput
                        label={t("common_foundation")}
                        value={APPLICATION.COMMON_FOUNDATION}
                        disabled={props.model.disabled}
                        onClick={(e) => applicationHandler(e)}
                        className="chkbox__rtl"
                      />
                      <AvCheckbox
                        customInput
                        label={t("total_care")}
                        value={APPLICATION.TOTAL_CARE}
                        disabled={props.model.disabled}
                        onClick={(e) => applicationHandler(e)}
                        className="chkbox__rtl"
                      />
                      <AvCheckbox
                        customInput
                        label={t("transaction_server")}
                        value={APPLICATION.TRANSACTION_SERVER}
                        disabled={props.model.disabled}
                        onClick={(e) => applicationHandler(e)}
                        className="chkbox__rtl"
                      />
                      <AvCheckbox
                        customInput
                        label={t("reports_manager")}
                        value={APPLICATION.REPORTS_MANAGER}
                        disabled={props.model.disabled}
                        onClick={(e) => applicationHandler(e)}
                        className="chkbox__rtl"
                      />
                    </AvCheckboxGroup>
                  </FormInputWrapper>

                  {!props.model.isActive ? (
                    <AvGroup>
                      <Protect
                        itemType={SCREEN_ELEMENT_TYPES.FIELD}
                        itemName="field_isActive"
                      >
                        <Label htmlFor="isActive" className="ml-3">
                          <p>{t("is_active")}</p>

                          <CustomCheckbox
                            className="custom-control custom-checkbox z-index"
                            name="isActive"
                            id="isActive"
                            disabled={props.model.disabled}
                            value={props.model.isActive}
                          />
                        </Label>
                      </Protect>
                    </AvGroup>
                  ) : (
                    ""
                  )}
                </div>
              </AvForm>
            </TabPane>

            <TabPane tabId="foundationPrivilegeTab">
              <div className="form-height overflow-y">
                <PrivilegesComponent
                  {...props}
                  formFieldList={formFieldList}
                  applicationId={APPLICATION.COMMON_FOUNDATION}
                  setFormFieldList={setFormFieldList}
                />
              </div>
            </TabPane>
            <TabPane tabId="totalCarePrivilegeTab">
              <div className="form-height overflow-y">
                <PrivilegesComponent
                  {...props}
                  formFieldList={formFieldList}
                  applicationId={APPLICATION.TOTAL_CARE}
                  setFormFieldList={setFormFieldList}
                />
              </div>
            </TabPane>
            <TabPane tabId="transactionServerPrivilegeTab">
              <div className="form-height overflow-y">
                <PrivilegesComponent
                  {...props}
                  formFieldList={formFieldList}
                  applicationId={APPLICATION.TRANSACTION_SERVER}
                  setFormFieldList={setFormFieldList}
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
                  form="RolesForm"
                  className="submit-button"
                  onClick={() => {
                    addInvalidationClass(selectedApplication);
                  }}
                  disabled={props.model.disabled}
                >
                  {props.roleId ? t("update") : t("submit")}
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
  roleId: state.role.roleId,
  allScreens: state.role.allScreenItems,
  roleScreens: state.role.roleScreenItems,
  spinnerActions: state.system.spinnerActions,
});

// Mapping the component's props to the related actions
const mapDispatchToProps = (dispatch) => ({
  addItem: (data, gridState) => dispatch(roleActions.addItem(data, gridState)),
  updateItem: (id, data, gridState) =>
    dispatch(roleActions.updateItem(id, data, gridState)),
  isModalFormVisible: (flag) =>
    dispatch(systemActions.isModalFormVisible(flag)),
});

// mapping actions via props
export default connect(mapStateToProps, mapDispatchToProps)(RoleForm);
