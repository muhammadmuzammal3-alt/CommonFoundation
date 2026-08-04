import React, { useState, useEffect } from "react";
import Select from "react-select";
import { connect } from "react-redux";
import { toast } from "react-toastify";
import { useTranslation } from "react-i18next";
import ChevronLeftIcon from "mdi-react/ChevronLeftIcon";
import ChevronRightIcon from "mdi-react/ChevronRightIcon";
import { Container, Row, Col, Button } from "reactstrap";
import {
  AvForm,
  AvCheckbox,
  AvCheckboxGroup,
} from "availity-reactstrap-validation";
import {
  OPERATIONAL_STATUS,
  SCREEN_ELEMENT_TYPES,
} from "../../../../../system";
import { SEVERITY } from "../../../Constants";
import { alertsSetupActions } from "../../../Redux/Actions";
import { allSharedComponents, customToast } from "../../../../../shared";
import { CustomStyle } from "../../../../../shared/components/Multi-Select-Custom-Style/CustomStyle";

//You can extract any shared component needed from here.
const { FormInputWrapper, SelectableTree, DragableModal } = allSharedComponents;

const TriggersTab = (props) => {
  const { t } = useTranslation("common");

  const [selectedNodes, setSelectedNodes] = useState([]);
  const [selectedStatus, setSelectedStatus] = useState([]);
  const [selectedSeverity, setSelectedSeverity] = useState([]);
  const [selectableTree, setSelectableTree] = useState([...props.treeData]);
  const [selectedSpecificMessages, setSelectedSpecificMessages] = useState([]);
  const [treeModal, setTreeModal] = useState(false);
  const treeModeltoggle = (flag) => {
    setTreeModal(!treeModal); //Used to toggle Modal.
  };

  const handleSubmit = (event, values) => {
    if (
      selectedNodes.length === 0 &&
      selectedSeverity.length === 0 &&
      values.opperationalStatusIds.length === 0 &&
      (selectedSpecificMessages === null ||
        (selectedSpecificMessages && selectedSpecificMessages.length === 0))
    ) {
      customToast(t("please_select_atleast_one_field"), toast.TYPE.ERROR);
      return;
    }
    let dataToSend = {
      ...values,
      severityIds: selectedSeverity,
      globalCategories: selectedNodes,
      globalMessages: selectedSpecificMessages,
    };

    props.setFormState({ ...props.formState, ...dataToSend });
    props.nextStep();
  };

  const statusHandler = (e) => {
    e.persist();
    const value = parseInt(e.target.value);

    // add to status list
    if (e.target.checked) {
      setSelectedStatus([...selectedStatus, value]);
    } else {
      // remove from status list
      setSelectedStatus(selectedStatus.filter((status) => status !== value));
    }
  };

  const severityHandler = (e) => {
    e.persist();
    const value = parseInt(e.target.value);

    // add to severity list
    if (e.target.checked) {
      setSelectedSeverity([...selectedSeverity, value]);
    } else {
      // remove from severity list
      setSelectedSeverity(
        selectedSeverity.filter((severity) => severity !== value)
      );
    }
  };

  //Set the updated tree from server into our local component state.
  useEffect(() => {
    setSelectableTree([...props.treeData]);
    //eslint-disable-next-line
  }, [props.treeData]);

  useEffect(() => {
    setSelectedSeverity(props.formState.severityIds);
    setSelectedStatus(props.formState.opperationalStatusIds);

    setSelectedNodes(props.formState.globalCategories);
    setSelectedSpecificMessages(props.formState.globalMessages);
  }, [props.model, props.formState]);

  return (
    <>
      <Container>
        <Row>
          <Col>
            <AvForm
              id="triggersForm"
              className="form"
              onValidSubmit={handleSubmit}
            >
              <div className="tab__height row m-0 tabs_scrollable">
                <FormInputWrapper
                  label="alerts_setup_specific_messages"
                  itemType={SCREEN_ELEMENT_TYPES.FIELD}
                  itemName="field_alerts_setup_specific_messages"
                >
                  <Select
                    isMulti
                    styles={CustomStyle}
                    name="specificMessagesId"
                    options={props.allGlobalMessage}
                    value={selectedSpecificMessages}
                    onChange={(e) => {
                      setSelectedSpecificMessages(e);
                    }}
                    maxMenuHeight={200}
                    getOptionLabel={(x) => t(x.description)}
                    getOptionValue={(x) => x.id}
                    className="z-index1"
                    classNamePrefix=""
                    isDisabled={props.model.disabled}
                  />
                </FormInputWrapper>
                <FormInputWrapper
                  label="alerts_setup_message_categories"
                  itemType={SCREEN_ELEMENT_TYPES.FIELD}
                  itemName="field_alerts_setup_message_categories"
                >
                  <Select
                    isMulti
                    styles={CustomStyle}
                    name="messageCategoriesId"
                    options={[]}
                    noOptionsMessage={() => null}
                    value={selectedNodes}
                    getOptionLabel={(j) => t(j.description)}
                    getOptionValue={(k) => k.id}
                    className="z-index2"
                    classNamePrefix=""
                    isDisabled={props.model.disabled}
                    onMenuOpen={() => treeModeltoggle(true)}
                    onChange={(newValues) => {
                      if (newValues === null) {
                        setSelectedNodes([]);
                      } else {
                        setSelectedNodes(newValues);
                      }
                    }}
                  />
                </FormInputWrapper>
                <FormInputWrapper
                  label="alerts_setup_when_status_is_changed"
                  itemType={SCREEN_ELEMENT_TYPES.FIELD}
                  itemName="field_alerts_setup_when_status_is_changed"
                >
                  <AvCheckboxGroup
                    inline
                    name="opperationalStatusIds"
                    value={props.formState.opperationalStatusIds}
                    className="custom_checkbox inline"
                  >
                    <AvCheckbox
                      customInput
                      label={t("out_of_order")}
                      className="chkbox__rtl checkbox-width"
                      value={OPERATIONAL_STATUS.OUT_OF_ORDER}
                      onClick={statusHandler}
                      disabled={props.model.disabled}
                    />
                    <AvCheckbox
                      customInput
                      label={t("working_with_errors")}
                      className="chkbox__rtl checkbox-width"
                      value={OPERATIONAL_STATUS.ERRORS}
                      onClick={statusHandler}
                      disabled={props.model.disabled}
                    />
                    <AvCheckbox
                      customInput
                      label={t("needs_attention")}
                      className="chkbox__rtl checkbox-width"
                      value={OPERATIONAL_STATUS.ATTENTION}
                      onClick={statusHandler}
                      disabled={props.model.disabled}
                    />
                    <AvCheckbox
                      customInput
                      label={t("unknown")}
                      className="chkbox__rtl checkbox-width"
                      value={OPERATIONAL_STATUS.UNKNOWN}
                      onClick={statusHandler}
                      disabled={props.model.disabled}
                    />
                  </AvCheckboxGroup>
                </FormInputWrapper>
                <FormInputWrapper
                  label="alerts_setup_message_following_categories"
                  itemType={SCREEN_ELEMENT_TYPES.FIELD}
                  itemName="field_alerts_setup_message_following_categories"
                >
                  <AvCheckboxGroup
                    inline
                    name="severityIds"
                    className="custom_checkbox"
                    value={selectedSeverity}
                  >
                    <AvCheckbox
                      customInput
                      value={SEVERITY.INFO}
                      label={t("info")}
                      className="chkbox__rtl"
                      onClick={severityHandler}
                      disabled={props.model.disabled}
                      checked={selectedSeverity.some(
                        (severity) => severity === SEVERITY.INFO
                      )}
                    />
                    <AvCheckbox
                      customInput
                      value={SEVERITY.WARNING}
                      label={t("warning")}
                      className="chkbox__rtl"
                      onClick={severityHandler}
                      disabled={props.model.disabled}
                      checked={selectedSeverity.some(
                        (severity) => severity === SEVERITY.WARNING
                      )}
                    />
                    <AvCheckbox
                      customInput
                      value={SEVERITY.ERROR}
                      label={t("errors")}
                      className="chkbox__rtl"
                      onClick={severityHandler}
                      disabled={props.model.disabled}
                      checked={selectedSeverity.some(
                        (severity) => severity === SEVERITY.ERROR
                      )}
                    />
                  </AvCheckboxGroup>
                </FormInputWrapper>
              </div>
            </AvForm>
            <hr />
            <div className="tabs_spinner">
              <Button
                type="button"
                color="success"
                className="icon btn btn-prev btn-success btn-sm pull-left"
                onClick={props.previousTab}
                disabled={props.model.disabled}
              >
                <p>
                  <ChevronLeftIcon /> {t("previous")}
                </p>
              </Button>
              <Button
                type="submit"
                color="success"
                form="triggersForm"
                className="icon icon--right btn btn-next btn-success btn-sm pull-right"
                disabled={props.model.disabled}
              >
                <p>
                  {t("next")} <ChevronRightIcon />
                </p>
              </Button>
            </div>
          </Col>
        </Row>
      </Container>
      <DragableModal
        size="lg"
        modal={treeModal}
        classHandle="handle"
        toggle={treeModeltoggle}
        firstComponentName={""}
        firstSpinnerConstant={""}
        headerTitle={t("global_categories")}
      >
        <div className="form-height-without-tabs scrollable">
          <SelectableTree
            selectLeafsOnly={false}
            selectedNodes={selectedNodes}
            isMultiSelectionEnabled={true}
            setSelectedNodes={setSelectedNodes}
            selectableTree={[...selectableTree]}
            openAllSelectedNodeAnssestors={true}
            setSelectableTree={setSelectableTree}
          />
        </div>
        <hr />
        <Button
          type="button"
          color="success"
          className="submit-button"
          onClick={() => treeModeltoggle(false)}
        >
          {t("submit")}
        </Button>
      </DragableModal>
    </>
  );
};

// Mapping the component's props to the reducer's state
const mapStateToProps = (state) => {
  return {
    formState: state.alertsSetup.formState,
    treeData: state.globalMessagesCategories.treeData,
    allGlobalMessage: state.alertsSetup.allGlobalMessage,
  };
};

// Mapping the component's props to the related actions
const mapDispatchToProps = (dispatch) => {
  return {
    setFormState: (data) => dispatch(alertsSetupActions.setFormState(data)),
  };
};

//mapping actions via props
export default connect(mapStateToProps, mapDispatchToProps)(TriggersTab);
