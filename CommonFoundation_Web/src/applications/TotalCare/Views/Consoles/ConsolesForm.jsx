import React, { useState, useEffect } from "react";
import { connect } from "react-redux";
import Select from "react-select";
import classnames123 from "classnames";
import { useTranslation } from "react-i18next";
import LoadingIcon from "mdi-react/LoadingIcon";
import {
  Row,
  Badge,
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
import { consolesActions } from "../../Redux/Actions";
import { consolesConstants } from "../../Constants";
import {
  allSharedComponents,
  addInvalidationClass,
  checkOnBlurValidation,
} from "../../../../shared";
import {
  GENERIC_CRUD,
  SCREEN_ELEMENT_TYPES,
  VIEW_TYPE,
} from "../../../../system";
import GlobalMessagesTab from "./Tabs/GlobalMessagesTab";
import LocationTab from "./Tabs/LocationTab";
import ServicePointsTab from "./Tabs/ServicePointsTab";
import ServiceGroupsTab from "./Tabs/ServiceGroupsTab";
import OperationalStatusTab from "./Tabs/OperationalStatusTab";

//You can extract any shared component needed from here.
const { Protect, CustomCheckbox, FormInputWrapper, SelectableTree } =
  allSharedComponents;

const { COMPONENT_NAME } = consolesConstants;
const { CREATE, UPDATE } = GENERIC_CRUD;

const allViewTypes = [
  {
    id: VIEW_TYPE.CONDENSED,
    name: "condensed",
  },
  {
    id: VIEW_TYPE.DETAILED,
    name: "detailed",
  },
  {
    id: VIEW_TYPE.ICON,
    name: "icon",
  },
  {
    id: VIEW_TYPE.GOOGLE,
    name: "google",
  },
];

const ConsolesForm = (props) => {
  //Used for translation of key words.
  const { t } = useTranslation("common");

  const spinner = React.useCallback(
    (type) =>
      props.spinnerActions.findIndex((f) => f === COMPONENT_NAME + type),
    [props.spinnerActions]
  );

  const [selectedColour, setSelectedColour] = useState(props.model.colour);

  const [selectedOperationalStatus, setSelectedOperationalStatus] = useState(
    props.model.operationalStatusIds
      ? [...props.model.operationalStatusIds]
      : []
  );

  const [consolesGlobalCategoriesState, setConsolesGlobalCategoriesState] =
    useState([...props.consolesGlobalCategoriesState]);

  const [selectedGlobalCategories, setConsolesGlobalCategories] = useState([
    ...props.consolesGlobalCategories,
  ]);

  const [activeTab, setActiveTab] = useState("generalTab");
  const toggleTab = (tab) => {
    if (activeTab !== tab) setActiveTab(tab);
  };

  const handleSubmit = (event, values) => {
    if (selectedColour === "" || selectedColour === null) {
      return;
    }
    if (selectedOperationalStatus.length === 0) {
      setActiveTab("operationalStatusTab");
      return;
    }
    let locationIds = [];
    let consolesServicePointsIds = [];
    let consolesServiceGroupsIds = [];
    let consolesGlobalMessagesIds = [];
    let consolesGlobalCategoriesIds = [];
    let operationalStatusIds = [];

    if (props.consolesLocations) {
      locationIds = props.consolesLocations.map((location) => location.id);
    }
    if (props.consolesServicePoints) {
      consolesServicePointsIds = props.consolesServicePoints.map(
        (servicePoint) => servicePoint.id
      );
    }
    if (props.consolesServiceGroups) {
      consolesServiceGroupsIds = props.consolesServiceGroups.map(
        (servicePoint) => servicePoint.id
      );
    }
    if (props.consolesGlobalMessages) {
      consolesGlobalMessagesIds = props.consolesGlobalMessages.map(
        (globalMessage) => globalMessage.id
      );
    }
    if (selectedGlobalCategories) {
      consolesGlobalCategoriesIds = selectedGlobalCategories.map(
        (globalCategory) => globalCategory.id
      );
    }
    if (selectedOperationalStatus) {
      operationalStatusIds = selectedOperationalStatus.map((status) => status);
    }

    let dataToSend = {
      ...values,
      locationIds: locationIds,
      servicePointIds: consolesServicePointsIds,
      servicePointGroupIds: consolesServiceGroupsIds,
      globalMessageIds: consolesGlobalMessagesIds,
      globalCategoryIds: consolesGlobalCategoriesIds,
      operationalStatusIds: operationalStatusIds,
      colourId: selectedColour.id,
    };

    // update case
    if (props.model.id) {
      props.updateItem(
        props.model.id,
        { ...props.model, ...dataToSend },
        props.gridState
      );
    } //add case
    else {
      props.addItem({ ...dataToSend }, props.gridState);
    }
  };

  useEffect(() => {
    if (props.consolesGlobalCategories) {
      setConsolesGlobalCategories(props.consolesGlobalCategories);
    }
    //eslint-disable-next-line
  }, [props.consolesGlobalCategories]);

  useEffect(() => {
    if (props.model.id) {
      props.getConsoleDataById(props.model.id);
    }
    //eslint-disable-next-line
  }, []);

  const operationalStatusHandler = (e) => {
    e.persist();
    const value = parseInt(e.target.value);

    // add to application list
    if (e.target.checked) {
      setSelectedOperationalStatus([...selectedOperationalStatus, value]);
    } else {
      // remove from application list
      setSelectedOperationalStatus(
        selectedOperationalStatus.filter(
          (operationalStatus) => operationalStatus !== value
        )
      );
    }
  };

  return (
    <Container>
      <Row>
        <Col>
          <div className="tabs tabs--justify tabs-scrollbar">
            <div className="tabs__wrapper">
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
                      active: activeTab === "operationalStatusTab",
                    })}
                    onClick={() => {
                      toggleTab("operationalStatusTab");
                    }}
                  >
                    {`${t("operational_status")} ( ${
                      selectedOperationalStatus
                        ? selectedOperationalStatus.length
                        : 0
                    } )`}
                  </NavLink>
                </NavItem>
                <NavItem className="cursor_pointer">
                  <NavLink
                    className={classnames123({
                      active: activeTab === "servicePointsTab",
                    })}
                    onClick={() => {
                      toggleTab("servicePointsTab");
                    }}
                  >
                    {`${t("service_points")} ( ${
                      props.consolesServicePoints.length
                    } )`}
                  </NavLink>
                </NavItem>
                <NavItem className="cursor_pointer">
                  <NavLink
                    className={classnames123({
                      active: activeTab === "serviceGroupsTab",
                    })}
                    onClick={() => {
                      toggleTab("serviceGroupsTab");
                    }}
                  >
                    {`${t("service_groups")} ( ${
                      props.consolesServiceGroups.length
                    } )`}
                  </NavLink>
                </NavItem>
                <NavItem className="cursor_pointer">
                  <NavLink
                    className={classnames123({
                      active: activeTab === "locationTab",
                    })}
                    onClick={() => {
                      toggleTab("locationTab");
                    }}
                  >
                    {`${t("locations")} ( ${props.consolesLocations.length} )`}
                  </NavLink>
                </NavItem>
                <NavItem className="cursor_pointer">
                  <NavLink
                    className={classnames123({
                      active: activeTab === "globalMessagesTab",
                    })}
                    onClick={() => {
                      toggleTab("globalMessagesTab");
                    }}
                  >
                    {`${t("global_messages")} ( ${
                      props.consolesGlobalMessages.length
                    } )`}
                  </NavLink>
                </NavItem>
                <NavItem className="cursor_pointer">
                  <NavLink
                    className={classnames123({
                      active: activeTab === "globalCategoriesTab",
                    })}
                    onClick={() => {
                      toggleTab("globalCategoriesTab");
                    }}
                  >
                    {`${t("global_categories")} ( ${
                      props.consolesGlobalCategories.length
                    } )`}
                  </NavLink>
                </NavItem>
              </Nav>
            </div>
          </div>
          <TabContent activeTab={activeTab}>
            <TabPane tabId="generalTab">
              <div className="form-height scrollable">
                <AvForm
                  className="form"
                  id="ConsolesForm"
                  onValidSubmit={handleSubmit}
                >
                  <div className="row m-0">
                    <FormInputWrapper
                      label="consoles_name"
                      isRequired
                      itemType={SCREEN_ELEMENT_TYPES.FIELD}
                      itemName="field_name"
                    >
                      <AvField
                        type="text"
                        name="name"
                        maxLength="50"
                        required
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
                      label="consoles_description"
                      isRequired
                      itemType={SCREEN_ELEMENT_TYPES.FIELD}
                      itemName="field_description"
                    >
                      <AvField
                        type="text"
                        name="description"
                        maxLength="50"
                        required
                        className="input-height"
                        value={props.model.description}
                        disabled={props.model.disabled}
                      />
                    </FormInputWrapper>
                    <FormInputWrapper
                      isRequired
                      label="consoles_view_type"
                      itemName="field_view_type"
                      itemType={SCREEN_ELEMENT_TYPES.FIELD}
                    >
                      <AvField
                        type="select"
                        name="viewTypeId"
                        id="selectedViewTypeId"
                        value={props.model.viewTypeId}
                        disabled={props.model.disabled}
                        className="react-select theme-light react-select__control input-height select__field"
                        required
                      >
                        <option value="" disabled>
                          {t("select")}
                        </option>
                        {allViewTypes.map((viewType, index) => (
                          <option key={index} value={viewType.id}>
                            {t(viewType.name)}
                          </option>
                        ))}
                      </AvField>
                    </FormInputWrapper>
                    <FormInputWrapper
                      label={"consoles_color"}
                      isRequired={!props.isMultiEditEnabled}
                      itemType={SCREEN_ELEMENT_TYPES.FIELD}
                      itemName="field_color"
                    >
                      <Select
                        required
                        name="colour"
                        options={props.allColours}
                        value={selectedColour}
                        onBlur={(e) =>
                          checkOnBlurValidation(e, selectedColour, 0)
                        }
                        onChange={(e) => {
                          setSelectedColour(e);
                        }}
                        id="dropdownValidation"
                        maxMenuHeight={200}
                        getOptionLabel={(x) =>
                          x.colourB !== "" ? (
                            <Badge
                              style={{
                                backgroundColor: `#${x.colourB}`,
                                width: "50px",
                                height: "10px",
                              }}
                            >
                              <span></span>
                            </Badge>
                          ) : (
                            t("no_color")
                          )
                        }
                        getOptionValue={(x) => x.colourB}
                        className="react-select"
                        placeholder={t("select")}
                        classNamePrefix="react-select"
                        isSearchable={false}
                        isDisabled={props.model.disabled}
                      />
                    </FormInputWrapper>
                    <FormInputWrapper
                      label="consoles_add_to_dashboard"
                      itemName="field_add_to_dashboard"
                      itemType={SCREEN_ELEMENT_TYPES.FIELD}
                    >
                      <CustomCheckbox
                        id="addToDashboard"
                        name="addToDashboard"
                        value={props.model.addToDashboard}
                        disabled={props.model.disabled}
                        className="custom-control custom-checkbox z-index"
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
            <TabPane tabId="servicePointsTab">
              <div className="form-height scrollable">
                <ServicePointsTab {...props} />
              </div>
            </TabPane>
            <TabPane tabId="serviceGroupsTab">
              <div className="form-height scrollable">
                <ServiceGroupsTab {...props} />
              </div>
            </TabPane>
            <TabPane tabId="globalMessagesTab">
              <div className="form-height scrollable">
                <GlobalMessagesTab {...props} />
              </div>
            </TabPane>
            <TabPane tabId="globalCategoriesTab">
              <div className="form-height scrollable">
                <SelectableTree
                  selectedNodes={selectedGlobalCategories}
                  selectableTree={consolesGlobalCategoriesState}
                  setSelectedNodes={setConsolesGlobalCategories}
                  setSelectableTree={setConsolesGlobalCategoriesState}
                  selectLeafsOnly={false}
                  isMultiSelectionEnabled={true}
                  openAllSelectedNodeAnssestors={true}
                  rtl={props.rtl.direction}
                />
              </div>
            </TabPane>
            <TabPane tabId="locationTab">
              <div className="form-height scrollable">
                <LocationTab {...props} />
              </div>
            </TabPane>
            <TabPane tabId="operationalStatusTab">
              <div className="form-height scrollable">
                <OperationalStatusTab
                  {...props}
                  operationalStatusHandler={operationalStatusHandler}
                  selectedOperationalStatus={selectedOperationalStatus}
                  setSelectedOperationalStatus={setSelectedOperationalStatus}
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
                  form="ConsolesForm"
                  className="submit-button"
                  disabled={props.model.disabled}
                  onClick={() => {
                    addInvalidationClass(selectedColour);
                  }}
                >
                  {props.model.id ? t("update") : t("submit")}
                </Button>
              </Protect>
            )}
          </TabContent>
          <Row></Row>
        </Col>
      </Row>
    </Container>
  );
};

const mapStateToProps = (state) => ({
  rtl: state.rtl,
  spinnerActions: state.system.spinnerActions,
  allColours: state.globalMessages.allColours,
  consolesLocations: state.consoles.consolesLocations,
  consolesServicePoints: state.consoles.consolesServicePoints,
  consolesServiceGroups: state.consoles.consolesServiceGroups,
  consolesGlobalMessages: state.consoles.consolesGlobalMessages,
  consolesGlobalCategories: state.consoles.consolesGlobalCategories,
  consolesOperationalStatus: state.consoles.consolesOperationalStatus,
  consolesGlobalCategoriesState: state.consoles.consolesGlobalCategoriesState,
});

// Mapping the component's props to the related actions
const mapDispatchToProps = (dispatch) => ({
  addItem: (data, gridState) =>
    dispatch(consolesActions.addItem(data, gridState)),
  updateItem: (id, data, gridState) =>
    dispatch(consolesActions.updateItem(id, data, gridState)),
  getConsoleDataById: (id) => dispatch(consolesActions.getConsoleDataById(id)),
  updateConsolesCategoriesTreeState: (data) =>
    dispatch(consolesActions.updateConsolesCategoriesTreeState(data)),
});

// mapping actions via props
export default connect(mapStateToProps, mapDispatchToProps)(ConsolesForm);
