import React, { useState, useEffect } from "react";
import Select from "react-select";
import { connect } from "react-redux";
import classnames123 from "classnames";
import { toast } from "react-toastify";
import { useTranslation } from "react-i18next";
import LoadingIcon from "mdi-react/LoadingIcon";
import {
  Badge,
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
import {
  AvForm,
  AvField,
  AvRadioGroup,
  AvRadio,
} from "availity-reactstrap-validation";
import {
  globalMessagesActions,
  downtimeMessagesListsActions,
} from "../../Redux/Actions";
import { globalMessagesConstants } from "../../Constants";
import {
  allSharedComponents,
  customToast,
  addInvalidationClass,
  checkOnBlurValidation,
} from "../../../../shared";
import {
  GENERIC_CRUD,
  SCREEN_ELEMENT_TYPES,
  MESSAGE_SEVERITY,
  MESSAGE_TYPE,
} from "../../../../system";

//You can extract any shared component needed from here.
const { Protect, CustomCheckbox, FormInputWrapper, SelectableTree } =
  allSharedComponents;

const { COMPONENT_NAME } = globalMessagesConstants;
const { CREATE, UPDATE } = GENERIC_CRUD;

const GlobalMesagesForm = (props) => {
  //Used for translation of key words.
  const { t } = useTranslation("common");

  const spinner = React.useCallback(
    (type) =>
      props.spinnerActions.findIndex((f) => f === COMPONENT_NAME + type),
    [props.spinnerActions]
  );

  const [selectedNodes, setSelectedNodes] = useState(
    props.model.globalCategory ? [{ id: props.model.globalCategory.id }] : []
  );
  const [selectableTree, setSelectableTree] = useState(props.treeData);

  const [selectedColour, setSelectedColour] = useState(
    props.model.colour !== "" ? props.model.colour : null
  );

  const [colorFieldLabelState, setcolorFieldLabelState] = useState(
    props.model.colour ? props.model.colour.colourB : null
  );

  const [selectedDowntimeCategory, setSelectedDowntimeCategory] = useState(
    props.model.downtimeMessageCategory
  );

  const [selectedDowntimeCategoryNodes, setSelectedDowntimeCategoryNodes] =
    useState(
      props.model.downtimeCategorySetupId
        ? [{ id: props.model.downtimeCategorySetupId }]
        : []
    );

  const [selectableDowntimeCategoryTree, setSelectableDowntimeCategoryTree] =
    useState(props.downtimeCategoryTreeData);

  const [activeTab, setActiveTab] = useState("generalTab");
  const toggleTab = (tab) => {
    if (activeTab !== tab) setActiveTab(tab);
  };

  const handleSubmit = (event, values) => {
    if (selectedColour.colourB === null && !props.isMultiEditEnabled) {
      return;
    }
    if (
      selectedNodes &&
      selectedNodes.length < 1 &&
      !props.isMultiEditEnabled
    ) {
      customToast(t("Please Select Global Category"), toast.TYPE.ERROR);
      setActiveTab("globalCategoriesTab");
      return;
    }
    if (
      selectedDowntimeCategoryNodes &&
      selectedDowntimeCategoryNodes.length < 1 &&
      !props.isMultiEditEnabled
    ) {
      customToast(t("Please Select Downtime Category"), toast.TYPE.ERROR);
      setActiveTab("downtimeCategoryTab");
      return;
    }
    let dataToSend = {
      ...values,
      globalCategoryId:
        selectedNodes && selectedNodes.length > 0 ? selectedNodes[0].id : null,
      downtimeCategorySetupId:
        selectedDowntimeCategoryNodes &&
        selectedDowntimeCategoryNodes.length > 0
          ? selectedDowntimeCategoryNodes[0].id
          : null,
      severityId: values.severityId !== "" ? values.severityId - 1 : null,
      sourceId: values.sourceId !== "" ? values.sourceId - 1 : null,
      colourId: selectedColour.id,
    };
    if (
      dataToSend.colourId === "" &&
      dataToSend.sourceId === null &&
      dataToSend.severityId === null &&
      dataToSend.globalCategoryId === null &&
      dataToSend.downtimeCategorySetupId === null
    ) {
      customToast(t("Please Select Atlest One Field."), toast.TYPE.ERROR);
      return;
    }
    //add case
    if (!props.isMultiEditEnabled && !props.model.id) {
      props.addItem({ ...dataToSend }, props.gridState);
    }
    // update case
    else if (props.model.id) {
      props.updateItem(
        props.model.id,
        { ...props.model, ...dataToSend },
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
        props.updateAllSelectedItems({ ...dataToSend }, props.gridState);
      } else {
        const object = {
          ...dataToSend,
          globalMessageIds: [...selectedRowsIds],
          globalCategoryId:
            selectedNodes && selectedNodes.length > 0
              ? selectedNodes[0].id
              : null,
        };
        props.multipleUpdateItem(object, props.gridState);
      }
    }
  };

  useEffect(() => {
    if (
      selectedDowntimeCategory !== null &&
      selectedDowntimeCategory !== undefined
    ) {
      props.getTreeData(selectedDowntimeCategory.id);
    }
    // eslint-disable-next-line
  }, [selectedDowntimeCategory]);

  //Set the updated tree from server into our local component state.
  useEffect(() => {
    setSelectableTree([...props.treeData]);
    //eslint-disable-next-line
  }, [props.treeData]);

  useEffect(() => {
    setSelectableDowntimeCategoryTree([...props.downtimeCategoryTreeData]);
  }, [props.downtimeCategoryTreeData]);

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
                  active: activeTab === "globalCategoriesTab",
                })}
                onClick={() => {
                  toggleTab("globalCategoriesTab");
                }}
              >
                {t("global_categories")}
              </NavLink>
            </NavItem>
            <NavItem className="cursor_pointer">
              <NavLink
                className={classnames123({
                  active: activeTab === "downtimeCategoryTab",
                })}
                onClick={() => {
                  toggleTab("downtimeCategoryTab");
                }}
              >
                {t("downtime_category")}
              </NavLink>
            </NavItem>
          </Nav>

          <TabContent activeTab={activeTab}>
            <TabPane tabId="generalTab">
              <div className="form-height scrollable">
                <AvForm
                  className="form"
                  id="GlobalMesagesForm"
                  onValidSubmit={handleSubmit}
                >
                  <div className="row m-0">
                    {!props.isMultiEditEnabled ? (
                      <>
                        <FormInputWrapper
                          label="global_messages_code"
                          isRequired
                          itemType={SCREEN_ELEMENT_TYPES.FIELD}
                          itemName="field_global_code"
                        >
                          <AvField
                            type="text"
                            name="globalCode"
                            maxLength="50"
                            required
                            className="input-height"
                            value={props.model.globalCode}
                            disabled={props.model.disabled}
                          />
                        </FormInputWrapper>
                        <FormInputWrapper
                          label="global_messages_description"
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
                            value={t(props.model.description)}
                            disabled={props.model.disabled}
                            errorMessage={t("configurational_data_field")}
                            validate={{
                              required: { value: true },
                              pattern: { value: /^[A-Za-z0-9\s]+$/ },
                            }}
                          />
                        </FormInputWrapper>
                      </>
                    ) : (
                      ""
                    )}
                    <FormInputWrapper
                      label="global_messages_severity"
                      isRequired={!props.isMultiEditEnabled}
                      itemType={SCREEN_ELEMENT_TYPES.FIELD}
                      itemName="field_message_severity"
                    >
                      <AvRadioGroup
                        className="bg__img__none"
                        inline
                        name="severityId"
                        required={!props.isMultiEditEnabled}
                        value={
                          props.model.severityId != null
                            ? props.model.severityId + 1
                            : null
                        }
                      >
                        <AvRadio
                          className="radio-button ml-1"
                          label={t("info")}
                          value={MESSAGE_SEVERITY.INFO}
                          disabled={props.model.disabled}
                        />
                        <AvRadio
                          className="radio-button ml-1"
                          label={t("warning")}
                          value={MESSAGE_SEVERITY.WARNING}
                          disabled={props.model.disabled}
                        />
                        <AvRadio
                          className="radio-button ml-1"
                          label={t("error")}
                          value={MESSAGE_SEVERITY.ERROR}
                          disabled={props.model.disabled}
                        />
                      </AvRadioGroup>
                    </FormInputWrapper>
                    <FormInputWrapper
                      label={
                        colorFieldLabelState
                          ? "global_messages_color"
                          : "choose_color"
                      }
                      isRequired={!props.isMultiEditEnabled}
                      itemType={SCREEN_ELEMENT_TYPES.FIELD}
                      itemName="field_color"
                    >
                      <Select
                        required
                        name="colourB"
                        options={props.allColours}
                        value={selectedColour}
                        onBlur={(e) =>
                          checkOnBlurValidation(e, selectedColour, 0)
                        }
                        onChange={(e) => {
                          setSelectedColour(e);
                          setcolorFieldLabelState(e);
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
                      label="global_messages_message_type"
                      isRequired={!props.isMultiEditEnabled}
                      itemType={SCREEN_ELEMENT_TYPES.FIELD}
                      itemName="field_message_type"
                    >
                      <AvRadioGroup
                        className="bg__img__none"
                        inline
                        name="sourceId"
                        required={!props.isMultiEditEnabled}
                        value={
                          props.model.sourceId != null
                            ? props.model.sourceId + 1
                            : null
                        }
                      >
                        <AvRadio
                          className="radio-button ml-1"
                          label={t("system")}
                          value={MESSAGE_TYPE.SYSTEM}
                          disabled={props.model.disabled}
                        />
                        <AvRadio
                          className="radio-button ml-1"
                          label={t("application")}
                          value={MESSAGE_TYPE.APPLICATION}
                          disabled={props.model.disabled}
                        />
                        <AvRadio
                          className="radio-button ml-1"
                          label={t("user")}
                          value={MESSAGE_TYPE.USER}
                          disabled={props.model.disabled}
                        />
                      </AvRadioGroup>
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
            <TabPane tabId="globalCategoriesTab">
              <div className="form-height scrollable">
                <SelectableTree
                  selectableTree={selectableTree}
                  setSelectableTree={setSelectableTree}
                  isMultiSelectionEnabled={false}
                  selectLeafsOnly={true}
                  openAllSelectedNodeAnssestors={true}
                  selectedNodes={selectedNodes}
                  setSelectedNodes={setSelectedNodes}
                  rtl={props.rtl.direction}
                />
              </div>
            </TabPane>
            <TabPane tabId="downtimeCategoryTab">
              <div className="form-height scrollable">
                <div className=" col-md-12 col-sm-12 col-12">
                  <div className="form__form-group">
                    <span className="form__form-group-label">
                      {t("downtime_category_list")}
                    </span>
                    <div className="form__form-group-field">
                      <div className="form__form-group-input-wrap">
                        <Protect
                          itemType={SCREEN_ELEMENT_TYPES.FIELD}
                          itemName="field_downtime_category_list"
                        >
                          <Select
                            name="downtimeCategoryId"
                            options={props.allDowntimeMessagesList}
                            value={selectedDowntimeCategory}
                            onChange={setSelectedDowntimeCategory}
                            maxMenuHeight={200}
                            getOptionLabel={(x) => x.shortDescription}
                            getOptionValue={(x) => x.id}
                            className="react-select"
                            placeholder={t("select")}
                            classNamePrefix="react-select"
                            isDisabled={props.model.disabled}
                          />
                        </Protect>
                      </div>
                    </div>
                  </div>
                </div>
                {selectableDowntimeCategoryTree.length === 0 ? (
                  <div className="empty-tree">
                    <div className="text-center empty-table-row">
                      No Data Found!
                    </div>
                  </div>
                ) : (
                  <div className="downtime-category-tree">
                    <SelectableTree
                      selectableTree={selectableDowntimeCategoryTree}
                      setSelectableTree={setSelectableDowntimeCategoryTree}
                      isMultiSelectionEnabled={false}
                      selectLeafsOnly={true}
                      openAllSelectedNodeAnssestors={true}
                      selectedNodes={selectedDowntimeCategoryNodes}
                      setSelectedNodes={setSelectedDowntimeCategoryNodes}
                      rtl={props.rtl.direction}
                    />
                  </div>
                )}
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
                  form="GlobalMesagesForm"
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
        </Col>
      </Row>
    </Container>
  );
};

const mapStateToProps = (state) => ({
  rtl: state.rtl,
  spinnerActions: state.system.spinnerActions,
  selectedRows: state.system.selectedRows,
  everythingSelected: state.system.everythingSelected,
  treeData: state.globalMessagesCategories.treeData,
  allGlobalCategories: state.globalMessagesCategories.allGlobalCategories,
  allColours: state.globalMessages.allColours,
  allDowntimeMessagesList: state.downtimeMessagesLists.allDowntimeMessagesList,
  downtimeCategoryTreeData: state.downtimeMessagesLists.treeData,
});

// Mapping the component's props to the related actions
const mapDispatchToProps = (dispatch) => ({
  addItem: (data, gridState) =>
    dispatch(globalMessagesActions.addItem(data, gridState)),
  updateItem: (id, data, gridState) =>
    dispatch(globalMessagesActions.updateItem(id, data, gridState)),
  multipleUpdateItem: (data, gridState) =>
    dispatch(globalMessagesActions.multipleUpdateItem(data, gridState)),
  updateAllSelectedItems: (data, gridState) =>
    dispatch(globalMessagesActions.updateAllSelectedItems(data, gridState)),
  getTreeData: (id) => dispatch(downtimeMessagesListsActions.getTreeData(id)),
});

// mapping actions via props
export default connect(mapStateToProps, mapDispatchToProps)(GlobalMesagesForm);
