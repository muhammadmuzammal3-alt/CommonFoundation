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
  TabContent,
  TabPane,
  Nav,
  NavItem,
  NavLink,
  Button,
} from "reactstrap";
import { AvForm, AvField } from "availity-reactstrap-validation";
import { catalogueMessageConfigurationActions } from "../../Redux/Actions";
import { catalogueMessageConfigurationConstants } from "../../Constants";
import { allSharedComponents } from "../../../../shared";
import { GENERIC_CRUD, SCREEN_ELEMENT_TYPES } from "../../../../system";
import {
  addInvalidationClass,
  checkOnBlurValidation,
} from "../../../../shared";
import GlobalMessagesTabs from "./Tabs/GlobalMessagesTabs";

//You can extract any shared component needed from here.
const { Protect, CustomCheckbox, FormInputWrapper } = allSharedComponents;

const { COMPONENT_NAME } = catalogueMessageConfigurationConstants;
const { CREATE, UPDATE } = GENERIC_CRUD;

const CatalogueMessageConfigurationForm = (props) => {
  //Used for translation of key words.
  const { t } = useTranslation("common");

  const spinner = React.useCallback(
    (type) =>
      props.spinnerActions.findIndex((f) => f === COMPONENT_NAME + type),
    [props.spinnerActions]
  );

  const [selectedGlobalMessage, setSelectedGlobalMessage] = useState(
    props.model.globalMessage
  );
  const [selectedCatalogue, setSelectedCatalogue] = useState(
    props.model.messageCatalogue
  );
  const [selectedAllowDuplicateMessage, setSelectedAllowDuplicateMessage] =
    useState(props.model.allowDuplicateMsg);

  const [activeTab, setActiveTab] = useState("generalTab");
  const toggle = (tab) => {
    if (activeTab !== tab) setActiveTab(tab);
  };

  const handleSubmit = (event, values) => {
    // check null case to submit form
    if (
      selectedGlobalMessage === null ||
      selectedCatalogue === null ||
      selectedAllowDuplicateMessage === null
    ) {
      return;
    }

    let closingMessagesListIds = [];
    [...props.associatedGlobalMessages].forEach((globalMessage) => {
      closingMessagesListIds = [...closingMessagesListIds, globalMessage.id];
    });

    // check null case to submit form
    let dataToSend = {
      ...values,
      allowDuplicateMsgId: selectedAllowDuplicateMessage
        ? selectedAllowDuplicateMessage.id
        : null,
      messageCatalogueId: selectedCatalogue ? selectedCatalogue.id : null,
      globalMessageId: selectedGlobalMessage ? selectedGlobalMessage.id : null,
      closingMessagesList: closingMessagesListIds,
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
    if (props.model.id) {
      props.getAssociatedGlobalMessages(props.model.id);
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
                  active: activeTab === "closingMessageTab",
                })}
                onClick={() => {
                  toggle("closingMessageTab");
                }}
              >
                {t("closing_message")}
              </NavLink>
            </NavItem>
          </Nav>
          <TabContent activeTab={activeTab}>
            <TabPane tabId="generalTab" className="form-height scrollable">
              <AvForm
                className="form"
                id="CatalogueMessageConfigurationForm"
                onValidSubmit={handleSubmit}
              >
                <div className="outer-div row m-0">
                  <FormInputWrapper
                    label="catalogue_message_configuration_source_code"
                    isRequired
                    itemType={SCREEN_ELEMENT_TYPES.FIELD}
                    itemName="field_code"
                  >
                    <AvField
                      type="text"
                      name="originalCode"
                      maxLength="50"
                      required
                      className="input-height"
                      value={props.model.originalCode}
                      disabled={props.model.disabled}
                    />
                  </FormInputWrapper>
                  <FormInputWrapper
                    label="catalogue_message_configuration_source_description"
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
                    label="global_messages"
                    itemType={SCREEN_ELEMENT_TYPES.FIELD}
                    itemName="field_global_message"
                  >
                    <Select
                      name="globalMessagesId"
                      options={props.globalMessages}
                      value={selectedGlobalMessage}
                      onBlur={(e) =>
                        checkOnBlurValidation(e, selectedGlobalMessage, 0)
                      }
                      onChange={setSelectedGlobalMessage}
                      maxMenuHeight={200}
                      getOptionLabel={(x) => t(x.description)}
                      getOptionValue={(x) => x.id}
                      className="react-select"
                      placeholder={t("select")}
                      classNamePrefix="react-select"
                      isDisabled={props.model.disabled}
                    />
                  </FormInputWrapper>
                  <FormInputWrapper
                    isRequired
                    label="catalogue_configuration"
                    itemType={SCREEN_ELEMENT_TYPES.FIELD}
                    itemName="field_catalogue_configuration"
                  >
                    <Select
                      name="messageCatalogueId"
                      options={props.allCatalogueConfiguration}
                      value={selectedCatalogue}
                      onBlur={(e) =>
                        checkOnBlurValidation(e, selectedCatalogue, 1)
                      }
                      onChange={setSelectedCatalogue}
                      maxMenuHeight={200}
                      getOptionLabel={(x) => x.description}
                      getOptionValue={(x) => x.id}
                      className="react-select"
                      placeholder={t("select")}
                      classNamePrefix="react-select"
                      isDisabled={props.model.disabled}
                    />
                  </FormInputWrapper>
                  <FormInputWrapper
                    isRequired
                    label="catalogue_message_configuration_allow_duplicate_message"
                    itemType={SCREEN_ELEMENT_TYPES.FIELD}
                    itemName="field_allow_duplicate_message"
                  >
                    <Select
                      name="allowDuplicateMessageId"
                      options={props.allAllowDuplicateMessage}
                      value={selectedAllowDuplicateMessage}
                      onBlur={(e) =>
                        checkOnBlurValidation(
                          e,
                          selectedAllowDuplicateMessage,
                          2
                        )
                      }
                      onChange={setSelectedAllowDuplicateMessage}
                      maxMenuHeight={200}
                      getOptionLabel={(x) => x.name}
                      getOptionValue={(x) => x.id}
                      className="react-select"
                      placeholder={t("select")}
                      classNamePrefix="react-select"
                      isDisabled={props.model.disabled}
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
            </TabPane>
            <TabPane tabId="closingMessageTab">
              <div className="form-height scrollable">
                <GlobalMessagesTabs {...props} />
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
                  form="CatalogueMessageConfigurationForm"
                  className="submit-button"
                  disabled={props.model.disabled}
                  onClick={() => {
                    addInvalidationClass(
                      selectedGlobalMessage,
                      selectedCatalogue,
                      selectedAllowDuplicateMessage
                    );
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
  spinnerActions: state.system.spinnerActions,
  globalMessages: state.globalMessages.allGlobalMessages,
  associatedGlobalMessages: state.catalogueMessageConfiguration.globalMessages,
  allAllowDuplicateMessage:
    state.catalogueMessageConfiguration.allAllowDuplicateMessage,
  allCatalogueConfiguration:
    state.catalogueConfiguration.allCatalogueConfiguration,
});

// Mapping the component's props to the related actions
const mapDispatchToProps = (dispatch) => ({
  addItem: (data, gridState) =>
    dispatch(catalogueMessageConfigurationActions.addItem(data, gridState)),
  updateItem: (id, data, gridState) =>
    dispatch(
      catalogueMessageConfigurationActions.updateItem(id, data, gridState)
    ),
  getAssociatedGlobalMessages: (id) =>
    dispatch(
      catalogueMessageConfigurationActions.getAssociatedGlobalMessages(id)
    ),
});

// mapping actions via props
export default connect(
  mapStateToProps,
  mapDispatchToProps
)(CatalogueMessageConfigurationForm);
